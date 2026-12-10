using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Whale.Api.Controllers;
using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

[TestClass]
public sealed class BookingsControllerTests
{
    private static readonly DateTimeOffset MondayMorning = Harbor.At(TestData.Monday, new TimeOnly(8, 0));

    private static InMemoryBookingStore CreateStore(Tour tour) =>
        new(
            [tour],
            [
                new Booking(1, tour.Id, 1, 2, 1, MondayMorning),
                new Booking(2, tour.Id, 2, 1, 0, MondayMorning),
            ]);

    private static CustomerDirectory CreateCustomers() =>
        new(
        [
            new Customer(1, "first@example.com", "Test First", "555-0100"),
            new Customer(2, "second@example.com", "Test Second", "555-0199"),
        ]);

    private static BookingsController Create(int? callerId, InMemoryBookingStore store, ICustomerDirectory customers)
    {
        var time = new FixedTime(MondayMorning);
        var payments = new Mock<IPaymentGateway>();
        payments.Setup(p => p.AuthorizeAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("auth_test");
        var service = new BookingService(store, new TourSchedule(store, time), payments.Object, time);
        var controller = new BookingsController(store, customers, service, new InvoiceService(store, customers))
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
        if (callerId is not null)
        {
            controller.Request.Headers[CustomerControllerBase.CustomerHeader] = callerId.Value.ToString();
        }
        return controller;
    }

    [TestMethod]
    public void Get_ReturnsNotFoundWithoutDetailsForAnotherCustomersBooking()
    {
        var tour = TestData.Morning(TestData.Monday);
        var controller = Create(callerId: 1, CreateStore(tour), CreateCustomers());

        var result = controller.Get(2);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        Assert.IsNull(result.Value);
    }

    [TestMethod]
    public void Get_ReturnsTheCallersOwnBooking()
    {
        var tour = TestData.Morning(TestData.Monday);
        var controller = Create(callerId: 1, CreateStore(tour), CreateCustomers());

        var result = controller.Get(1);

        var details = result.Value;
        Assert.IsNotNull(details);
        Assert.AreEqual(1, details.Id);
        Assert.AreEqual(tour.Id, details.TourId);
        Assert.AreEqual(tour.Name, details.TourName);
        Assert.AreEqual("Test First", details.CustomerName);
        Assert.AreEqual("555-0100", details.CustomerPhone);
    }

    [TestMethod]
    public void Get_ReturnsUnauthorizedWithoutACustomerHeader()
    {
        var tour = TestData.Morning(TestData.Monday);
        var controller = Create(callerId: null, CreateStore(tour), CreateCustomers());

        var result = controller.Get(1);

        Assert.IsInstanceOfType<UnauthorizedResult>(result.Result);
    }

    [TestMethod]
    public void Get_ReturnsNotFoundForAnUnknownBooking()
    {
        var tour = TestData.Morning(TestData.Monday);
        var controller = Create(callerId: 1, CreateStore(tour), CreateCustomers());

        var result = controller.Get(999);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
    }

    [TestMethod]
    public async Task Create_ThenGetAsTheSameCustomerReturnsTheNewBooking()
    {
        var tour = TestData.Morning(TestData.Monday);
        var controller = Create(callerId: 1, CreateStore(tour), CreateCustomers());

        var created = await controller.Create(new BookingRequest(tour.Id, 2, 0), CancellationToken.None);

        var createdAt = created.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdAt);
        var createdDetails = createdAt.Value as BookingDetails;
        Assert.IsNotNull(createdDetails);

        var fetched = controller.Get(createdDetails.Id);

        var details = fetched.Value;
        Assert.IsNotNull(details);
        Assert.AreEqual(createdDetails.Id, details.Id);
        Assert.AreEqual("Test First", details.CustomerName);
    }
}
