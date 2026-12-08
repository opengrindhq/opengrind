You are given two whole numbers, `m` and `n`, which give the size of a grid: `m` rows and `n` columns. Alongside them comes a singly linked list, passed by its first node, holding integers.

Fill the grid with the list's values. The first value goes in the top-left cell. Each following value goes in the next cell along a clockwise spiral: right along the top row, down the right side, left along the bottom row, up the left side, then inward again.

Any cells the list does not reach hold `-1`. Return the grid as a list of rows.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- The list has between 1 and `m * n` nodes.
- `0 <= Node.val <= 1000`
