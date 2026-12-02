using System;
using System.Drawing;

namespace KeepAwake.UI
{
    /// <summary>Decides whether a remembered window position is still usable given the current monitor layout.</summary>
    public static class WindowPlacement
    {
        /// <summary>Height, in logical px, of the header strip that must stay reachable so the window can be dragged.</summary>
        private const int TopStripHeight = 40;

        /// <summary>
        /// Returns the top-left corner to use, or null when <paramref name="window"/> (placed at the saved position)
        /// does not cover at least half of its area across <paramref name="workAreas"/>, or its top strip (the
        /// draggable header, full width) does not land on any of them.
        /// </summary>
        public static Point? Clamp(Rectangle window, Rectangle[] workAreas)
        {
            if (workAreas == null || workAreas.Length == 0) return null;
            long area = (long)window.Width * window.Height;
            if (area <= 0) return null;

            long visible = 0;
            var topStrip = new Rectangle(window.X, window.Y, window.Width, Math.Min(TopStripHeight, window.Height));
            bool topStripVisible = false;
            foreach (var work in workAreas)
            {
                var overlap = Rectangle.Intersect(window, work);
                visible += (long)overlap.Width * overlap.Height;
                if (!topStripVisible && Rectangle.Intersect(topStrip, work).Width > 0 && Rectangle.Intersect(topStrip, work).Height > 0)
                    topStripVisible = true;
            }
            return visible * 2 >= area && topStripVisible ? (Point?)window.Location : null;
        }
    }
}
