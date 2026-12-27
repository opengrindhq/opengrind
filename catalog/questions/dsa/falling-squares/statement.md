Squares are dropped one at a time onto a flat x-axis. Square `i` has its left edge at `positions[i][0]` and a side length of `positions[i][1]`. Each one starts high above everything that has landed.

A square falls straight down until its bottom meets the x-axis or the top of a square that has already stopped. Two squares that only touch along a side do not stop each other. Once a square stops, it never moves.

After each square stops, record the height of the tallest stack so far, measured from the x-axis.

Return a list whose entry `i` is that height after square `i` has stopped.

<figure data-figure="question"></figure>

## Constraints

- `1 <= positions.length <= 1000`
- `1 <= positions[i][0] <= 10^8`
- `1 <= positions[i][1] <= 10^6`
