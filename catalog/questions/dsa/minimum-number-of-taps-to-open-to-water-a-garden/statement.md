A garden lies along a straight line from point 0 to point n. There are n + 1 taps, one at each whole point 0, 1, ..., n.

Tap `i` has a range `ranges[i]`. When it is open, it waters every spot within that range of its point, so it waters the stretch from `i - ranges[i]` to `i + ranges[i]`. Parts of that stretch that lie outside the garden do not matter.

Find the fewest taps that must be open so that every spot of the garden, from 0 to n inclusive, is watered. A tap's stretch includes both of its ends. If no choice of taps can water all of it, return -1.

## Constraints

- `1 <= n <= 10^4`
- `ranges.length == n + 1`
- `0 <= ranges[i] <= 100`
