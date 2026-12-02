using System.Drawing;
using KeepAwake.Core;
using KeepAwake.UI;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KeepAwake.Tests
{
    [TestClass]
    public class SettingsWindowPositionTests
    {
        [TestMethod]
        public void ToJson_ThenParse_RoundTripsWithPosition()
        {
            var original = new Settings { WindowX = 120, WindowY = -40 };

            var json = original.ToJson();
            var copy = Settings.Parse(json);

            StringAssert.Contains(json, "\"windowX\":120");
            StringAssert.Contains(json, "\"windowY\":-40");
            Assert.AreEqual(120, copy.WindowX);
            Assert.AreEqual(-40, copy.WindowY);
        }

        [TestMethod]
        public void ToJson_ThenParse_RoundTripsWithoutPosition()
        {
            var json = new Settings().ToJson();

            StringAssert.DoesNotMatch(json, new System.Text.RegularExpressions.Regex("windowX|windowY"));
            var copy = Settings.Parse(json);
            Assert.IsNull(copy.WindowX);
            Assert.IsNull(copy.WindowY);
        }

        [TestMethod]
        public void Parse_OnlyWindowX_LeavesBothNull()
        {
            var s = Settings.Parse("{\"windowX\":100}");

            Assert.IsNull(s.WindowX);
            Assert.IsNull(s.WindowY);
        }

        [TestMethod]
        public void Parse_OnlyWindowY_LeavesBothNull()
        {
            var s = Settings.Parse("{\"windowY\":100}");

            Assert.IsNull(s.WindowX);
            Assert.IsNull(s.WindowY);
        }

        [TestMethod]
        public void Parse_BothPresent_SetsBoth()
        {
            var s = Settings.Parse("{\"windowX\":10,\"windowY\":20}");

            Assert.AreEqual(10, s.WindowX);
            Assert.AreEqual(20, s.WindowY);
        }
    }

    [TestClass]
    public class WindowPlacementTests
    {
        private static readonly Rectangle[] SingleMonitor = { new Rectangle(0, 0, 1920, 1080) };

        [TestMethod]
        public void Clamp_FullyOnScreen_KeepsPosition()
        {
            var window = new Rectangle(100, 100, 360, 480);

            var result = WindowPlacement.Clamp(window, SingleMonitor);

            Assert.AreEqual(new Point(100, 100), result);
        }

        [TestMethod]
        public void Clamp_OffAllScreens_ReturnsNull()
        {
            var window = new Rectangle(5000, 5000, 360, 480);

            var result = WindowPlacement.Clamp(window, SingleMonitor);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Clamp_SixtyPercentVisible_IsKept()
        {
            // 360-wide window, 216 px (60%) on-screen, 144 px hanging off the right edge.
            var window = new Rectangle(1920 - 216, 100, 360, 480);

            var result = WindowPlacement.Clamp(window, SingleMonitor);

            Assert.AreEqual(new Point(1920 - 216, 100), result);
        }

        [TestMethod]
        public void Clamp_ThirtyPercentVisible_ReturnsNull()
        {
            // 360-wide window, 108 px (30%) on-screen, 252 px hanging off the right edge.
            var window = new Rectangle(1920 - 108, 100, 360, 480);

            var result = WindowPlacement.Clamp(window, SingleMonitor);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Clamp_SecondMonitorAtNegativeX_IsKept()
        {
            var workAreas = new[] { new Rectangle(0, 0, 1920, 1080), new Rectangle(-1920, 0, 1920, 1080) };
            var window = new Rectangle(-1800, 200, 360, 480);

            var result = WindowPlacement.Clamp(window, workAreas);

            Assert.AreEqual(new Point(-1800, 200), result);
        }

        [TestMethod]
        public void Clamp_TopStripAboveScreen_SixtyPercentVisible_ReturnsNull()
        {
            // 480-tall window, 288 px (60%) on-screen at the bottom; its top 40 px strip is entirely above y=0.
            var window = new Rectangle(100, -192, 360, 480);

            var result = WindowPlacement.Clamp(window, SingleMonitor);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Clamp_TopStripOverlapsScreen_IsKept()
        {
            // Mostly on-screen and the top strip still touches the work area, so the header stays reachable.
            var window = new Rectangle(100, -20, 360, 480);

            var result = WindowPlacement.Clamp(window, SingleMonitor);

            Assert.AreEqual(new Point(100, -20), result);
        }
    }
}
