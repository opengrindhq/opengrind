A row has `n` cells, numbered from 0 to `n - 1`. Cell `p` holds a single 1. Every other cell holds 0.

One move picks a block of `k` cells in a row that contains the 1, and reverses it. The first cell of the block swaps with the last, the second with the second last, and so on. The block must lie fully inside the row.

Some cells are in the list `banned`. A move is allowed only if the 1 does not land on a banned cell. The block may still contain banned cells.

<figure data-figure="question"></figure>

For every cell, find the fewest moves that bring the 1 there. Return the `n` answers in cell order. Cell `p` needs 0 moves, and a cell the 1 can never reach gets -1.

## Constraints

- `1 <= n <= 10^5`
- `0 <= p <= n - 1`
- `0 <= banned.length <= n - 1`
- `0 <= banned[i] <= n - 1`
- `1 <= k <= n`
- `banned[i] != p`
- All values in `banned` are distinct, in any order.
