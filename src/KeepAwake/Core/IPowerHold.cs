using System;
using System.Threading;
using KeepAwake.Native;

namespace KeepAwake.Core
{
    /// <summary>Holds the system (and, unless <see cref="DisplayRequired"/> is cleared, the display) awake while <see cref="Hold"/> is in effect.</summary>
    public interface IPowerHold : IDisposable
    {
        bool IsHeld { get; }

        /// <summary>False when Windows refused the last <see cref="Hold"/> request.</summary>
        bool LastHoldSucceeded { get; }

        /// <summary>
        /// True (the default) keeps the display on as well as the system; false lets the display sleep.
        /// Read when <see cref="Hold"/> starts, so release and hold again for a change to take effect.
        /// </summary>
        bool DisplayRequired { get; set; }

        void Hold();
        void Release();
    }

    /// <summary>
    /// Asserts ES_CONTINUOUS | ES_SYSTEM_REQUIRED (plus ES_DISPLAY_REQUIRED while <see cref="DisplayRequired"/> is set)
    /// from a dedicated thread, so the hold does not depend on the UI thread staying responsive.
    /// </summary>
    public sealed class ThreadPowerHold : IPowerHold
    {
        private readonly object _gate = new object();
        private ManualResetEventSlim _release;
        private Thread _thread;
        private volatile bool _lastHoldSucceeded = true;
        private volatile bool _displayRequired = true;

        public bool LastHoldSucceeded => _lastHoldSucceeded;

        public bool DisplayRequired
        {
            get => _displayRequired;
            set => _displayRequired = value;
        }

        /// <summary>Execution state Windows reported for the hold thread just before the last release (diagnostics and tests).</summary>
        public uint? StateBeforeRelease { get; private set; }

        public bool IsHeld
        {
            get { lock (_gate) return _thread != null; }
        }

        public void Hold()
        {
            lock (_gate)
            {
                if (_thread != null) return;
                // Read on the caller's thread so the hold thread sees one consistent set of flags.
                var flags = NativeMethods.ExecutionState.Continuous | NativeMethods.ExecutionState.SystemRequired;
                if (DisplayRequired) flags |= NativeMethods.ExecutionState.DisplayRequired;
                var release = new ManualResetEventSlim(false);
                var ready = new ManualResetEventSlim(false);
                var t = new Thread(() =>
                {
                    var previous = NativeMethods.SetThreadExecutionState(flags);
                    _lastHoldSucceeded = previous != 0;
                    ready.Set();
                    release.Wait();
                    StateBeforeRelease = (uint)NativeMethods.SetThreadExecutionState(NativeMethods.ExecutionState.Continuous);
                }, 64 * 1024)
                {
                    IsBackground = true,
                    Name = "KeepAwake.PowerHold",
                };
                t.Start();
                ready.Wait();
                ready.Dispose();
                _release = release;
                _thread = t;
            }
        }

        public void Release()
        {
            Thread t;
            ManualResetEventSlim release;
            lock (_gate)
            {
                t = _thread;
                release = _release;
                _thread = null;
                _release = null;
            }
            if (t == null) return;
            release.Set();
            if (t.Join(2000)) release.Dispose();
        }

        public void Dispose() => Release();
    }
}
