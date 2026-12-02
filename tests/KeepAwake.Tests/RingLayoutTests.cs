using KeepAwake.UI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KeepAwake.Tests
{
    [TestClass]
    public class RingLayoutTests
    {
        private const float Delta = 0.001f;

        [TestMethod]
        [DataRow(15f)] // "0"
        [DataRow(30f)] // "62"
        [DataRow(45f)] // "999"
        public void Compute_NumberGroupsDoNotOverlap(float hoursW)
        {
            const float hUnitW = 9f;
            const float minsW = 30f;

            var result = RingLayout.Compute(184f, hoursW, hUnitW, minsW, 13f, 2f, 7f, 1000f);

            Assert.IsTrue(result.HoursUnitX >= result.HoursX + hoursW);
            Assert.IsTrue(result.MinutesX >= result.HoursUnitX + hUnitW);
            Assert.IsTrue(result.MinutesUnitX >= result.MinutesX + minsW);
        }

        [TestMethod]
        public void Compute_CentresLayoutOnCx()
        {
            const float cx = 184f;

            var result = RingLayout.Compute(cx, 30f, 9f, 30f, 13f, 2f, 7f, 1000f);
            var midpoint = (result.HoursX + result.HoursX + result.Width) / 2f;

            Assert.AreEqual(cx, midpoint, Delta);
        }

        [TestMethod]
        public void Compute_FitsAtExactMaximumWidthButNotBelowIt()
        {
            const float width = 93f;

            var exact = RingLayout.Compute(184f, 30f, 9f, 30f, 13f, 2f, 7f, width);
            var tooNarrow = RingLayout.Compute(184f, 30f, 9f, 30f, 13f, 2f, 7f, width - 0.01f);

            Assert.AreEqual(width, exact.Width, Delta);
            Assert.IsTrue(exact.Fits);
            Assert.IsFalse(tooNarrow.Fits);
        }

        [TestMethod]
        public void Compute_NegativeWidthClampsToZero()
        {
            var result = RingLayout.Compute(100f, -5f, 0f, 0f, 0f, 0f, 0f, 10f);

            Assert.AreEqual(0f, result.Width, Delta);
            Assert.AreEqual(100f, result.HoursX, Delta);
        }

        [TestMethod]
        public void BaselineOffset_ReturnsPositiveDifferenceOrZero()
        {
            Assert.AreEqual(18f, RingLayout.BaselineOffset(30f, 12f), Delta);
            Assert.AreEqual(0f, RingLayout.BaselineOffset(10f, 12f), Delta);
        }
    }
}
