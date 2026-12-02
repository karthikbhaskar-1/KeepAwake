using System;
using System.Drawing;

namespace KeepAwake.UI
{
    /// <summary>Decides whether a remembered window position is still usable given the current monitor layout.</summary>
    public static class WindowPlacement
    {
        /// <summary>
        /// Returns the top-left corner to use, or null when <paramref name="window"/> (placed at the saved position)
        /// does not cover at least half of its area across <paramref name="workAreas"/>.
        /// </summary>
        public static Point? Clamp(Rectangle window, Rectangle[] workAreas)
        {
            if (workAreas == null || workAreas.Length == 0) return null;
            long area = (long)window.Width * window.Height;
            if (area <= 0) return null;

            long visible = 0;
            foreach (var work in workAreas)
            {
                var overlap = Rectangle.Intersect(window, work);
                visible += (long)overlap.Width * overlap.Height;
            }
            return visible * 2 >= area ? (Point?)window.Location : null;
        }
    }
}
