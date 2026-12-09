using Whale.Api.Data;
using Whale.Api.Models;
using Whale.Api.Services;

namespace Whale.Api.Tests;

[TestClass]
public sealed class Test1_12_TodaysToursEveningTests
{
    [TestMethod]
    public void Test1_12_Today_InTheEvening_StillListsTonightsDeparture()
    {
        // 5:30 PM harbor-local cruise on Monday.
        var tour = TestData.Sunset(TestData.Monday);
        var store = new InMemoryBookingStore([tour], []);

        // Front desk checks the "Today's tours" list at 8 PM harbor time the same day.
        var eightPm = new FixedTime(Harbor.At(TestData.Monday, new TimeOnly(20, 0)));

        var today = new TourSchedule(store, eightPm).Today();

        CollectionAssert.AreEqual(new[] { tour.Id }, today.Select(t => t.Id).ToArray(),
            "Tonight's 5:30 cruise should still appear on Today's tours at 8 PM local time.");
    }
}
