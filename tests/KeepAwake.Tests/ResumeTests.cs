using System;
using KeepAwake.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KeepAwake.Tests
{
    [TestClass]
    public class ResumeTests
    {
        private FakeClock _clock;
        private FakePowerHold _hold;
        private AwakeController _controller;

        [TestInitialize]
        public void SetUp()
        {
            _clock = new FakeClock { UtcNow = new DateTime(2024, 10, 30, 12, 0, 0, DateTimeKind.Utc) };
            _hold = new FakePowerHold();
            _controller = new AwakeController(_clock, _hold);
        }

        [TestCleanup]
        public void TearDown()
        {
            _controller.Dispose();
        }

        [TestMethod]
        public void NoteResume_ReturnsGapAndReassertsHoldWithoutExtendingSession()
        {
            _controller.Activate(TimeSpan.FromMinutes(30));
            var end = _controller.EndUtc;
            _controller.NoteSuspend();
            _clock.UtcNow = _clock.UtcNow.AddMinutes(5);

            Assert.AreEqual((TimeSpan?)TimeSpan.FromMinutes(5), _controller.NoteResume());
            Assert.AreEqual(1, _hold.ReleaseCalls);
            Assert.AreEqual(2, _hold.HoldCalls);
            Assert.AreEqual(end, _controller.EndUtc);
        }

        [TestMethod]
        public void NoteResume_WithoutSuspend_ReturnsNull_ButStillReassertsHoldWhileActive()
        {
            _controller.Activate(null);
            Assert.IsNull(_controller.NoteResume());
            // Modern Standby can deliver a resume without a matching suspend; the hold is re-asserted anyway.
            Assert.AreEqual(1, _hold.ReleaseCalls);
            Assert.AreEqual(2, _hold.HoldCalls);
        }

        [TestMethod]
        public void NoteResume_InactiveAtSuspend_ReturnsNull_ButStillReassertsHoldWhileActive()
        {
            _controller.NoteSuspend();
            _controller.Activate(null);
            Assert.IsNull(_controller.NoteResume());
            Assert.AreEqual(1, _hold.ReleaseCalls);
            Assert.AreEqual(2, _hold.HoldCalls);
        }

        [TestMethod]
        public void NoteResume_SecondCall_ReturnsNull_ButStillReassertsHoldWhileActive()
        {
            _controller.Activate(null);
            _controller.NoteSuspend();
            Assert.IsNotNull(_controller.NoteResume());
            Assert.IsNull(_controller.NoteResume());
            Assert.AreEqual(2, _hold.ReleaseCalls);
            Assert.AreEqual(3, _hold.HoldCalls);
        }

        [TestMethod]
        public void NoteResume_DeactivatedWhileAsleep_ReturnsNull()
        {
            _controller.Activate(null);
            _controller.NoteSuspend();
            _controller.Deactivate();
            Assert.IsNull(_controller.NoteResume());
            Assert.AreEqual(1, _hold.ReleaseCalls);
            Assert.AreEqual(1, _hold.HoldCalls);
        }
    }
}
