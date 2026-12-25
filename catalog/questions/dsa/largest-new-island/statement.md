You are given a grid of `0`s and `1`s. A `0` is water and a `1` is land that is already there.

You want to add one new island. A new island is a group of water cells joined to each other up, down, left or right. It may have any shape. None of its cells may touch existing land: not by sharing a side, and not by sharing only a corner. So a water cell can be part of the new island only if none of its eight surrounding cells is land.

The edge of the grid is not land. Cells outside the grid don't exist and are ignored.

<figure data-figure="question"></figure>

Return how many cells the largest new island can have. Existing land is never changed or counted. If no water cell can be used, return `0`.

## Constraints

- `1 <= rows, cols <= 300`
- Every cell is `0` or `1`.
