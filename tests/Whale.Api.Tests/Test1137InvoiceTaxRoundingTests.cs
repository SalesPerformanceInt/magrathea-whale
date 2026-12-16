using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

[TestClass]
public sealed class Test1137InvoiceTaxRoundingTests
{
    // TEST1-137: 2 adults on the Morning Whale Watch ($45.00 each) give a $90.00 subtotal.
    // 6.25% of $90.00 is $5.625, which rounds to $5.63 on the invoice, not $5.62.
    [TestMethod]
    public void TaxOn_RoundsHalfCentUp()
    {
        var morning = new Tour(1, "Morning Whale Watch", DateTimeOffset.UnixEpoch, 40, 45.00m, 30.00m);

        Assert.AreEqual(90.00m, InvoiceService.Subtotal(morning, 2, 0));
        Assert.AreEqual(5.63m, InvoiceService.TaxOn(90.00m));
        Assert.AreEqual(95.63m, InvoiceService.AmountDue(morning, 2, 0));
    }
}
