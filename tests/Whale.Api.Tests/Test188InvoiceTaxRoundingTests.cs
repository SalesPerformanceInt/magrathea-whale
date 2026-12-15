using Moq;
using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

/// <summary>
/// TEST1-88: Invoice tax a penny off.
/// 6.25% of $90.00 is $5.625, which rounds to $5.63, but the invoice shows $5.62.
/// </summary>
[TestClass]
public sealed class Test188InvoiceTaxRoundingTests
{
    [TestMethod]
    public void TEST1_88_TaxOn_RoundsHalfCentUp()
    {
        // 2 adults on the Morning Whale Watch at $45.00 each: subtotal $90.00.
        Assert.AreEqual(5.63m, InvoiceService.TaxOn(90.00m));
    }

    [TestMethod]
    public void TEST1_88_ForBooking_TwoAdultsOnMorningWhaleWatch_TaxIsFiveSixtyThree()
    {
        var morning = new Tour(1, "Morning Whale Watch", Harbor.At(new DateOnly(2024, 6, 3), new TimeOnly(10, 0)), 40, 45.00m, 30.00m);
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
