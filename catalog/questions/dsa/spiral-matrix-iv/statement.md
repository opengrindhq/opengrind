You are given two integers, `m` and `n`, and `head`, the first node of a singly linked list of integers.

Build a grid with `m` rows and `n` columns, and fill it with the list's values in list order. The first value goes in the top-left cell. The rest follow a clockwise spiral: right along the top row, down the right side, left along the bottom row, up the left side, then inward the same way.

If the list ends before the grid is full, every cell without a value holds `-1`. Return the grid as a list of rows, from top to bottom.

The picture shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- The list has between 1 and `m * n` nodes.
- `0 <= Node.val <= 1000`
