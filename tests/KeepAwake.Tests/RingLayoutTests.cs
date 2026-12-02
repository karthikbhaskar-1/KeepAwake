using System;
using System.Drawing;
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

        [TestMethod]
        public void Ascent_IsBetweenPointEightAndOnePointOneEm()
        {
            using (var font = new Font("Segoe UI", 36f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                var ascent = RingLayout.Ascent(font);

                Assert.IsTrue(ascent >= 0.8f * 36f, $"Ascent {ascent} should be at least {0.8f * 36f}.");
                Assert.IsTrue(ascent <= 1.1f * 36f, $"Ascent {ascent} should be at most {1.1f * 36f}.");
            }
        }

        [TestMethod]
        public void Compute_RightEdgeMirrorsLeftEdgeAroundCx()
        {
            const float cx = 184f, mUnitW = 13f;

            var result = RingLayout.Compute(cx, 30f, 9f, 30f, mUnitW, 2f, 7f, 1000f);

            Assert.AreEqual(cx - result.HoursX, result.MinutesUnitX + mUnitW - cx, Delta);
        }

        [TestMethod]
        public void Compute_LeavesExactlyTheRequestedGaps()
        {
            const float hoursW = 30f, hUnitW = 9f, minsW = 30f, mUnitW = 13f, numGap = 2f, unitGap = 7f;

            var result = RingLayout.Compute(184f, hoursW, hUnitW, minsW, mUnitW, numGap, unitGap, 1000f);

            Assert.AreEqual(numGap, result.HoursUnitX - (result.HoursX + hoursW), Delta);
            Assert.AreEqual(unitGap, result.MinutesX - (result.HoursUnitX + hUnitW), Delta);
            Assert.AreEqual(numGap, result.MinutesUnitX - (result.MinutesX + minsW), Delta);
        }

        [TestMethod]
        public void Compute_NaNInputBehavesAsZero()
        {
            var withNaN = RingLayout.Compute(100f, 30f, float.NaN, 40f, 13f, float.NaN, 7f, 1000f);
            var withZero = RingLayout.Compute(100f, 30f, 0f, 40f, 13f, 0f, 7f, 1000f);

            Assert.AreEqual(30f + 7f + 40f + 13f, withNaN.Width, Delta);
            Assert.AreEqual(withZero.HoursX, withNaN.HoursX, Delta);
            Assert.AreEqual(withZero.HoursUnitX, withNaN.HoursUnitX, Delta);
            Assert.AreEqual(withZero.MinutesX, withNaN.MinutesX, Delta);
            Assert.AreEqual(withZero.MinutesUnitX, withNaN.MinutesUnitX, Delta);
        }

        [TestMethod]
        public void Compute_InfiniteInputIsTreatedAsZero()
        {
            var result = RingLayout.Compute(100f, float.PositiveInfinity, 0f, float.NegativeInfinity, 0f, 0f, 0f, 10f);

            Assert.AreEqual(0f, result.Width, Delta);
            Assert.AreEqual(100f, result.HoursX, Delta);
        }
    }
}
