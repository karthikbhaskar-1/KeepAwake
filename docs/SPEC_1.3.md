# KeepAwake 1.3 - feature spec

Builds on 1.2.0 (docs/SPEC_1.2.md still applies). Same constraints: net48, no runtime packages, single exe under 1 MB,
no installer, no admin, no network, keep the custom look, 0.00% idle CPU, no new timers that tick while nothing is pending.

## Features

### F1. Keep screen on
- Setting "keepScreenOn": true by default. Tray menu: Options > "Keep screen on" (checkable).
- While active, true adds ES_DISPLAY_REQUIRED, so both the PC and the display stay awake.
- false is "system-only mode": the PC stays awake, the display may sleep; ES_DISPLAY_REQUIRED is dropped.
- The card reads "screen may sleep" when false, or "simulation keeps screen on" when Simulate activity is also on (its mouse nudge resets the display idle timer). The change applies to an active session immediately.

### F2. Show time left in the ring
- Setting "ringShowsRemaining": false by default. Tray menu: Options > "Show time left in ring" (checkable).
- For timed sessions the ring shows the time left, rounded up to the minute, with the label TIME LEFT; the subtitle
  reads "kept awake X · ends HH:mm".
- Forever is unchanged (there is no end time to count to).

### F3. Resume detection
- On sleep (PBT_APMSUSPEND) while active, note the time.
- On every resume while active the hold is re-asserted (Modern Standby may skip PBT_APMSUSPEND), after the expiry and battery checks; if a suspend was noted, the gap is 1 minute or more and the hold succeeded, show the toast "Windows slept for X. Keeping awake again."
- Timed sessions keep their end time; sleep does not move it.

### F4. Remember window position
- Settings "windowX" and "windowY", both ints or neither. Saved on hide, at the end of a drag, and on quit; only when changed.
- Restored only if at least half of the window and its top 40 px strip are on a screen work area; else centred. Checked again each time the window is shown from the tray (a monitor may have gone). Never saved before the window was first shown.

### F5. Keyboard shortcuts
- Esc hides the window to the tray.
- Space starts or stops keeping awake; after Tab navigation, Space presses the focused button instead. Key auto-repeat is ignored.

### Also in 1.2.1
- Ring centre fix: the units no longer overlap the digits.

## Settings keys

| Key | Type | Default |
|---|---|---|
| `keepScreenOn` | bool | `true` |
| `ringShowsRemaining` | bool | `false` |
| `windowX` | int | absent until first save |
| `windowY` | int | absent until first save |

`windowX` and `windowY` are persisted together (both or neither). Missing keys keep their defaults; unknown keys are ignored.

## Menu layout

Tray > Options, in order:
- Simulate activity
- Stop when on battery
- Stop when Windows is locked
- Keep screen on
- Show time left in ring

## Tests

- 186 total (145 in 1.2.0, 157 in 1.2.1). New tests cover F1-F5 and the review fixes. Review: docs/REVIEW_1.3.md.
