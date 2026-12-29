You have a grid with `width` columns and `height` rows. You put a 0 or a 1 in every cell.

A block is any `n` by `n` square of cells inside the grid. Blocks may overlap. Every block may hold at most `limit` ones.

Return the largest number of ones the whole grid can hold.

The picture shows the first example: an empty grid, one of its blocks, and the limit.

<figure data-figure="question"></figure>

## Constraints

- `1 <= width <= 1000`
- `1 <= height <= 1000`
- `1 <= n <= min(width, height)`
- `0 <= limit <= n * n`
