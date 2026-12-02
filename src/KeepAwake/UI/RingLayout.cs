using System;
using System.Drawing;

namespace KeepAwake.UI
{
    /// <summary>Horizontal layout of the ring-centre time ("62h 09m"): x of each piece, total width, and whether it fits the ring.</summary>
    public readonly struct RingLayoutResult
    {
        public RingLayoutResult(float hoursX, float hoursUnitX, float minutesX, float minutesUnitX, float width, bool fits)
        {
            HoursX = hoursX;
            HoursUnitX = hoursUnitX;
            MinutesX = minutesX;
            MinutesUnitX = minutesUnitX;
            Width = width;
            Fits = fits;
        }

        /// <summary>Left edge of the hours digits.</summary>
        public float HoursX { get; }
        /// <summary>Left edge of the "h" unit.</summary>
        public float HoursUnitX { get; }
        /// <summary>Left edge of the minutes digits.</summary>
        public float MinutesX { get; }
        /// <summary>Left edge of the "m" unit.</summary>
        public float MinutesUnitX { get; }
        /// <summary>Total width of the line, centred on cx.</summary>
        public float Width { get; }
        /// <summary>True when <see cref="Width"/> does not exceed the maximum passed to <see cref="RingLayout.Compute"/>.</summary>
        public bool Fits { get; }
    }

    /// <summary>Pure layout maths for the ring-centre time. No GDI+ calls, so it can be unit tested.</summary>
    public static class RingLayout
    {
        /// <summary>
        /// Lays out hours, "h", minutes, "m" centred on <paramref name="cx"/>. Negative inputs are treated as 0 so a bad
        /// measurement cannot pull the line apart.
        /// </summary>
        public static RingLayoutResult Compute(float cx, float hoursW, float hUnitW, float minsW, float mUnitW, float numGap, float unitGap, float maxWidth)
        {
            cx = Math.Max(0, cx);
            hoursW = Math.Max(0, hoursW);
            hUnitW = Math.Max(0, hUnitW);
            minsW = Math.Max(0, minsW);
            mUnitW = Math.Max(0, mUnitW);
            numGap = Math.Max(0, numGap);
            unitGap = Math.Max(0, unitGap);
            maxWidth = Math.Max(0, maxWidth);

            float width = hoursW + numGap + hUnitW + unitGap + minsW + numGap + mUnitW;
            float hoursX = cx - width / 2;
            float hoursUnitX = hoursX + hoursW + numGap;
            float minutesX = hoursUnitX + hUnitW + unitGap;
            float minutesUnitX = minutesX + minsW + numGap;
            return new RingLayoutResult(hoursX, hoursUnitX, minutesX, minutesUnitX, width, width <= maxWidth);
        }

        /// <summary>How far down (px) to draw a unit string so its baseline matches the big digits' baseline.</summary>
        public static float BaselineOffset(float bigAscent, float unitAscent) => Math.Max(0, bigAscent - unitAscent);

        /// <summary>Distance (px) from the top of a line box to the baseline, for a font in GraphicsUnit.Pixel.</summary>
        public static float Ascent(Font f) => f.Size * f.FontFamily.GetCellAscent(f.Style) / f.FontFamily.GetEmHeight(f.Style);
    }
}
