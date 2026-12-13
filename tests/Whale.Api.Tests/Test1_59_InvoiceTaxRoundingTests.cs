using Moq;
using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

[TestClass]
public sealed class Test1_59_InvoiceTaxRoundingTests
{
    private static Tour MorningWhaleWatch() =>
        new(1, "Morning Whale Watch", Harbor.At(new DateOnly(2024, 6, 3), new TimeOnly(10, 0)), 40, 45.00m, 30.00m);

    [TestMethod]
    public void TaxOn_RoundsHalfCentUp()
    {
        // 6.25% of $90.00 is $5.625, which rounds up to $5.63.
        Assert.AreEqual(5.63m, InvoiceService.TaxOn(90.00m));
    }

    [TestMethod]
    public void ForBooking_TwoAdultsOnMorningWhaleWatch_TaxIsFiveSixtyThree()
    {
        var tour = MorningWhaleWatch();
        var store = new InMemoryBookingStore([tour]);
        var customers = new Mock<ICustomerDirectory>();
        customers.Setup(c => c.Find(7)).Returns(new Customer(7, "user@example.com", "Test User", ""));
        var service = new InvoiceService(store, customers.Object);

        var invoice = service.ForBooking(new Booking(55, tour.Id, 7, 2, 0, DateTimeOffset.UnixEpoch));

        Assert.AreEqual(90.00m, invoice.Subtotal);
        Assert.AreEqual(5.63m, invoice.Tax);
        Assert.AreEqual(95.63m, invoice.Total);
    }
}
