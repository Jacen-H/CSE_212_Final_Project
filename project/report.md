## Week 11: Array/List Implementation (`Playlist1`)

### Edge Cases Handled
- `PlayNext()` and `Reset()` on an empty playlist
- `RemoveSong()` when the song is not found
- `MoveSongUp()` when already first and `MoveSongDown()` when already last
- `MoveSongUp()` / `MoveSongDown()` when the song is not found
- `PlayNext()` returning `null` after playing the last song, and restarting from the start after `Reset()`
- Duplicate songs allowed, with `RemoveSong`, `MoveSongUp`, and `MoveSongDown` acting on the first matching song

### Assumptions
- Song equivalence compares `Title` and `Artist` case-insensitively (`StringComparison.OrdinalIgnoreCase`).
- `PlayNext()` advances through the list once until `Reset()` resets playback to the start.
- Removing or swapping songs updates `_currentIndex` so playback state stays consistent.

### Challenge & Solution
- **Challenge:** Keeping `_currentIndex` accurate when songs are removed or swapped before or at the current playback index.
- **Solution:** Adjusted `_currentIndex` in helper logic on removals and swaps, then covered those paths with unit tests.