using Whale.Api.Data;
using Whale.Api.Services;

namespace Whale.Api.Tests;

// TEST1-83: a customer opened the booking page at 10:15, was offered the
// 10:00 Morning Whale Watch, and booking it failed with "This tour has
// already departed." The page lists what /tours/today returns, so a tour
// that has already departed must not be offered there as bookable.
[TestClass]
public sealed class Test1_83_BookingPageTests
{
    [TestMethod]
    public void Today_Test1_83_DoesNotOfferDepartedToursForBooking()
    {
        var time = new FixedTime(Harbor.At(TestData.Monday, new TimeOnly(10, 15)));
        var store = SeedData.CreateStore(time);
        var schedule = new TourSchedule(store, time);

        var offered = schedule.Today().Select(t => t.Id).ToArray();

        // At 10:15 the 10:00 Morning Whale Watch (202611161) has departed;
        // only the 17:30 Harbor Sunset Cruise is still bookable today.
        CollectionAssert.AreEqual(new[] { 202611162 }, offered);
    }
}
