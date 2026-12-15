using Moq;
using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

[TestClass]
public sealed class Test1_112InvoiceTaxRoundingTests
{
    // TEST1-112: 6.25% of $90.00 is $5.625, which rounds to $5.63, not $5.62.
    [TestMethod]
    public void Test1_112_TaxOn_RoundsHalfCentUp()
    {
        Assert.AreEqual(5.63m, InvoiceService.TaxOn(90.00m));
    }

    // TEST1-112: a booking for 2 adults on the Morning Whale Watch ($45.00 each)
    // has a $90.00 subtotal, so the invoice tax should be $5.63.
    [TestMethod]
    public void Test1_112_ForBooking_TwoAdultsMorningWhaleWatch_TaxIsFiveSixtyThree()
    {
        var morning = new Tour(1, "Morning Whale Watch", new DateTimeOffset(2026, 11, 16, 10, 0, 0, TimeSpan.FromHours(-5)), 40, 45.00m, 30.00m);
        var store = new InMemoryBookingStore([morning]);
        var customers = new Mock<ICustomerDirectory>();
        customers.Setup(c => c.Find(7)).Returns(new Customer(7, "user@example.com", "Test User", ""));
        var service = new InvoiceService(store, customers.Object);

        var invoice = service.ForBooking(new Booking(55, morning.Id, 7, 2, 0, DateTimeOffset.UnixEpoch));

        Assert.AreEqual(90.00m, invoice.Subtotal);
        Assert.AreEqual(5.63m, invoice.Tax);
        Assert.AreEqual(95.63m, invoice.Total);
    }
}
