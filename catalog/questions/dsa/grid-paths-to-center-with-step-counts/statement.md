You are given a square grid of integers, `grid`, with `N` rows and `N` columns. `N` is odd, so the grid has one center cell, at row `N // 2` and column `N // 2`.

A path starts on any of the four corner cells and moves by jumps:

- From a cell holding `v`, a jump moves exactly `v` cells up, down, left or right.
- A jump must land inside the grid. The cells it passes over don't count as landed on.
- A cell holding `0` can't be left.
- A path never lands on the same cell twice. Its starting corner counts as landed on.
- A path ends as soon as it lands on the center.

Return the number of different paths that end on the center. Two paths are different if the cells they land on, in order, are different. If there are none, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= N <= 5`, and `N` is odd
- `0 <= grid[i][j] <= 9`
