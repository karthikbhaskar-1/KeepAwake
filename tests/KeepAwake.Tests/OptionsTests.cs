using System;
using KeepAwake.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KeepAwake.Tests
{
    /// <summary>The two 1.3 options: "Keep screen on" (system-only mode when off) and "Show time left in ring".</summary>
    [TestClass]
    public class OptionsTests
    {
        private const string OldJson =
            "{\"lastDurationMinutes\":480,\"lastUntil\":\"\",\"simulateActivity\":true,\"theme\":\"Dark\",\"stopOnBattery\":true,\"stopWhenLocked\":true,\"hotkey\":\"Ctrl+Alt+K\"}";

        private static readonly DateTime Start = new DateTime(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc);

        [TestMethod]
        public void Defaults_KeepScreenOnOn_AndRingShowsRemainingOff()
        {
            var s = new Settings();

            Assert.IsTrue(s.KeepScreenOn);
            Assert.IsFalse(s.RingShowsRemaining);
        }

        [TestMethod]
        public void NewKeys_RoundTrip_WhenChanged()
        {
            var original = new Settings { KeepScreenOn = false, RingShowsRemaining = true };

            var json = original.ToJson();
            StringAssert.Contains(json, "\"keepScreenOn\":false");
            StringAssert.Contains(json, "\"ringShowsRemaining\":true");
            var copy = Settings.Parse(json);
            Assert.IsFalse(copy.KeepScreenOn);
            Assert.IsTrue(copy.RingShowsRemaining);
        }

        [TestMethod]
        public void NewKeys_RoundTrip_AtDefaults()
        {
            var json = new Settings().ToJson();

            StringAssert.Contains(json, "\"keepScreenOn\":true");
            StringAssert.Contains(json, "\"ringShowsRemaining\":false");
            var copy = Settings.Parse(json);
            Assert.IsTrue(copy.KeepScreenOn);
            Assert.IsFalse(copy.RingShowsRemaining);
        }

        [TestMethod]
        public void OldJsonWithoutNewKeys_GivesDefaults_AndKeepsOtherKeys()
        {
            var s = Settings.Parse(OldJson);

            Assert.IsTrue(s.KeepScreenOn, "keepScreenOn missing must default to true");
            Assert.IsFalse(s.RingShowsRemaining, "ringShowsRemaining missing must default to false");
            Assert.AreEqual(480, s.LastDurationMinutes);
            Assert.IsTrue(s.SimulateActivity);
            Assert.AreEqual(ThemeMode.Dark, s.ThemeMode);
            Assert.IsTrue(s.StopOnBattery);
            Assert.IsTrue(s.StopWhenLocked);
        }

        [TestMethod]
        public void KeepScreenOn_OnlyChangesOnExactTrueOrFalse()
        {
            Assert.IsTrue(Settings.Parse("{\"keepScreenOn\":null}").KeepScreenOn);
            Assert.IsTrue(Settings.Parse("{\"keepScreenOn\":\"nonsense\"}").KeepScreenOn);
            Assert.IsTrue(Settings.Parse("{\"keepScreenOn\":\"True\"}").KeepScreenOn, "only the exact lowercase literal should flip it");
            Assert.IsFalse(Settings.Parse("{\"keepScreenOn\":\"false\"}").KeepScreenOn);
            Assert.IsTrue(Settings.Parse("{\"keepScreenOn\":\"true\"}").KeepScreenOn);
        }

        [TestMethod]
        public void ThreadPowerHold_DisplayRequiredDefaultsToTrue()
        {
            using (var hold = new ThreadPowerHold())
            {
                Assert.IsTrue(hold.DisplayRequired);
                Assert.IsFalse(hold.IsHeld);
            }
        }

        [TestMethod]
        public void RingRemainingParts_RoundsUpToWholeMinute()
        {
            TimeFormat.RingRemainingParts(new TimeSpan(0, 0, 59, 59, 500), out var h, out var m);
            Assert.AreEqual("1", h);
            Assert.AreEqual("00", m);

            TimeFormat.RingRemainingParts(new TimeSpan(0, 0, 30), out h, out m);
            Assert.AreEqual("0", h);
            Assert.AreEqual("01", m);

            TimeFormat.RingRemainingParts(TimeSpan.Zero, out h, out m);
            Assert.AreEqual("0", h);
            Assert.AreEqual("00", m);
        }

        [TestMethod]
        public void RingRemainingParts_ExactMinutesDoNotRoundUp()
        {
            // A whole number of minutes must not become one more because of floating-point error.
            foreach (int minutes in new[] { 1, 5, 30, 60, 90, 480, 1440 })
            {
                TimeFormat.RingRemainingParts(TimeSpan.FromMinutes(minutes), out var h, out var m);
                Assert.AreEqual((minutes / 60).ToString(), h, minutes + " min");
                Assert.AreEqual((minutes % 60).ToString("00"), m, minutes + " min");
            }
        }

        [TestMethod]
        public void RingRemainingParts_NegativeClampsToZero()
        {
            TimeFormat.RingRemainingParts(TimeSpan.FromSeconds(-3), out var h, out var m);

            Assert.AreEqual("0", h);
            Assert.AreEqual("00", m);
        }

        [TestMethod]
        public void SetDisplayRequired_WhileActive_ReHoldsOnce_AndKeepsPeriod()
        {
            var hold = new FakePowerHold();
            using (var c = new AwakeController(new FakeClock { UtcNow = Start }, hold))
            {
                c.Activate(TimeSpan.FromHours(1));
                int holds = hold.HoldCalls, releases = hold.ReleaseCalls, period = c.PeriodId, stateChanges = 0;
                c.StateChanged += (s, e) => stateChanges++;

                c.SetDisplayRequired(false);

                Assert.AreEqual(holds + 1, hold.HoldCalls, "exactly one new Hold");
                Assert.AreEqual(releases + 1, hold.ReleaseCalls, "exactly one Release");
                Assert.IsFalse(hold.DisplayRequired);
                Assert.IsTrue(hold.IsHeld);
                Assert.IsTrue(c.IsActive);
                Assert.AreEqual(period, c.PeriodId, "same period");
                Assert.AreEqual(0, stateChanges, "no StateChanged");

                // Setting the same value again changes nothing on the hold.
                c.SetDisplayRequired(false);
                Assert.AreEqual(holds + 1, hold.HoldCalls);
                Assert.AreEqual(releases + 1, hold.ReleaseCalls);

                // Back on: one more release and hold.
                c.SetDisplayRequired(true);
                Assert.AreEqual(holds + 2, hold.HoldCalls);
                Assert.AreEqual(releases + 2, hold.ReleaseCalls);
                Assert.IsTrue(hold.DisplayRequired);
                Assert.AreEqual(period, c.PeriodId);
                Assert.AreEqual(0, stateChanges);
            }
        }

        [TestMethod]
        public void SetDisplayRequired_WhileInactive_DoesNotHold_ButIsRemembered()
        {
            var hold = new FakePowerHold();
            using (var c = new AwakeController(new FakeClock { UtcNow = Start }, hold))
            {
                c.SetDisplayRequired(false);

                Assert.AreEqual(0, hold.HoldCalls);
                Assert.AreEqual(0, hold.ReleaseCalls);
                Assert.IsFalse(hold.DisplayRequired);
                Assert.AreEqual(AwakeState.Inactive, c.State);

                // The next hold uses the remembered value without any extra re-hold.
                c.Activate(null);
                Assert.AreEqual(1, hold.HoldCalls);
                Assert.AreEqual(0, hold.ReleaseCalls);
                Assert.IsFalse(hold.DisplayRequired);
            }
        }
    }
}
