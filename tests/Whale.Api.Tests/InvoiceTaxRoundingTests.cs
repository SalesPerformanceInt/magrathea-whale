using Moq;
using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

[TestClass]
public sealed class InvoiceTaxRoundingTests
{
    private static readonly Tour Morning = TestData.Morning(TestData.Monday);

    [TestMethod]
    public void TEST1_172_TaxOn_RoundsHalfCentUp()
    {
        Assert.AreEqual(5.63m, InvoiceService.TaxOn(90.00m));
    }

    [TestMethod]
    public void TEST1_172_ForBooking_TwoAdultsMorningWhaleWatch_TaxIs563()
    {
        var store = new InMemoryBookingStore([Morning]);
        var customers = new Mock<ICustomerDirectory>();
        customers.Setup(c => c.Find(7)).Returns(new Customer(7, "user@example.com", "Test User", ""));
        var service = new InvoiceService(store, customers.Object);

        var invoice = service.ForBooking(new Booking(56, Morning.Id, 7, 2, 0, DateTimeOffset.UnixEpoch));

        Assert.AreEqual(90.00m, invoice.Subtotal);
        Assert.AreEqual(5.63m, invoice.Tax);
        Assert.AreEqual(95.63m, invoice.Total);
    }
}
