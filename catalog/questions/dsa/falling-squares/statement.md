Squares are dropped one at a time onto a flat x-axis, each from high above everything else. Square `i` has its left edge at x-coordinate `positions[i][0]` and a side length of `positions[i][1]`.

A square falls straight down until its bottom meets the x-axis, or the top of a square that has already stopped beneath it. Squares that only meet along a side do not stop each other. Once a square stops, it stays where it is.

After each square stops, record the height of the tallest stack so far.

Return a list whose entry `i` is that height after square `i` has been dropped.

## Constraints

- `1 <= positions.length <= 1000`
- `1 <= positions[i][0] <= 10^8`
- `1 <= positions[i][1] <= 10^6`
