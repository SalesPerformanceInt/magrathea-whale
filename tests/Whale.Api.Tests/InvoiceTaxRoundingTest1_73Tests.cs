using Moq;
using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

// TEST1-73: Invoice tax a penny off.
// Booking for 2 adults on the Morning Whale Watch ($45.00 each) has a subtotal
// of $90.00. Tax at 6.25% is $5.625, which must round half-up to $5.63, but the
// invoice shows $5.62.
[TestClass]
public sealed class InvoiceTaxRoundingTest1_73Tests
{
    private static readonly Tour Morning =
        new(1, "Morning Whale Watch", Harbor.At(new DateOnly(2024, 6, 3), new TimeOnly(10, 0)), 40, 45.00m, 30.00m);

    [TestMethod]
    public void TaxOn_RoundsHalfCentsUp_TEST1_73()
    {
        Assert.AreEqual(5.63m, InvoiceService.TaxOn(90.00m));
    }

    [TestMethod]
    public void ForBooking_TwoAdultsMorningWatch_TaxIsFiveSixtyThree_TEST1_73()
    {
        var store = new InMemoryBookingStore([Morning]);
        var customers = new Mock<ICustomerDirectory>();
        customers.Setup(c => c.Find(7)).Returns(new Customer(7, "user@example.com", "Test User", ""));
        var service = new InvoiceService(store, customers.Object);

        var invoice = service.ForBooking(new Booking(55, Morning.Id, 7, 2, 0, DateTimeOffset.UnixEpoch));

        Assert.AreEqual(90.00m, invoice.Subtotal);
        Assert.AreEqual(5.63m, invoice.Tax);
        Assert.AreEqual(95.63m, invoice.Total);
    }
}
