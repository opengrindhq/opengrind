You are given a grid of zeros and ones with `width` columns and `height` rows. Each cell holds either 0 or 1, and you choose the values.

A square block is any `n` by `n` square of adjacent cells inside the grid: `n` consecutive rows crossed with `n` consecutive columns. Every square block may hold at most `limit` ones.

Return the largest number of ones the grid can hold while every square block respects that limit.

## Constraints

- `1 <= width <= 1000`
- `1 <= height <= 1000`
- `1 <= n <= min(width, height)`
- `0 <= limit <= n * n`
