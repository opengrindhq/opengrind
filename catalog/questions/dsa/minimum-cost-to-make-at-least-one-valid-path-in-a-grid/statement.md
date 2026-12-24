You are given an `m x n` grid of integers. Each cell holds an arrow, written as a number:

- `1` points right, to `(r, c + 1)`
- `2` points left, to `(r, c - 1)`
- `3` points down, to `(r + 1, c)`
- `4` points up, to `(r - 1, c)`

An arrow may point outside the grid.

You start at the top-left cell `(0, 0)` and may only move the way a cell's arrow points. The goal is the bottom-right cell `(m - 1, n - 1)`. Before you start, you may change arrows. Changing one cell's arrow to any other direction costs `1`.

Return the smallest total cost that lets you reach the bottom-right cell. If the arrows already lead there, or the grid is a single cell, that is `0`.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `m == grid.length`
- `n == grid[0].length`
- `1 <= m, n <= 100`
- `1 <= grid[i][j] <= 4`
