using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Whale.Api.Controllers;
using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

[TestClass]
public sealed class BookingsControllerTest143
{
    private static readonly DateTimeOffset MondayMorning = Harbor.At(TestData.Monday, new TimeOnly(8, 0));

    private static BookingsController Create(int callerId, InMemoryBookingStore store, ICustomerDirectory customers)
    {
        var time = new FixedTime(MondayMorning);
        var payments = new Mock<IPaymentGateway>();
        var service = new BookingService(store, new TourSchedule(store, time), payments.Object, time);
        var controller = new BookingsController(store, customers, service, new InvoiceService(store, customers))
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
        controller.Request.Headers[CustomerControllerBase.CustomerHeader] = callerId.ToString();
        return controller;
    }

    [TestMethod]
    public void Get_DoesNotRevealAnotherCustomersBooking()
    {
        var tour = TestData.Morning(TestData.Monday);
        var store = new InMemoryBookingStore([tour], [new Booking(10, tour.Id, 2, 2, 0, MondayMorning)]);
        var customers = new CustomerDirectory(
        [
            new Customer(1, "caller@example.com", "Test Caller", "555-0100"),
            new Customer(2, "owner@example.com", "Test Owner", "555-0199"),
        ]);
        var controller = Create(callerId: 1, store, customers);

        var result = controller.Get(10);

        Assert.IsNull(
            result.Value,
            $"Customer 1 must not see customer 2's booking, but GET /bookings/10 returned it, " +
            $"including the owner's name '{result.Value?.CustomerName}' and phone '{result.Value?.CustomerPhone}'.");
        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
    }
}
