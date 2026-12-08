A row has `n` cells numbered from 0 to `n - 1`. Every cell holds 0 except cell `p`, which holds a single 1.

One move picks a block of `k` consecutive cells that lies inside the row and contains the 1. The move reverses the block: the cell at its left end swaps with the cell at its right end, the next pair swaps, and so on inward. The 1 moves with the reversal. A move is allowed only if the 1 lands on a cell that is not in `banned`.

For every cell `i`, find the fewest moves that bring the 1 to cell `i`, or -1 if no sequence of moves can. Return the `n` answers in cell order. Cell `p` needs no moves.

## Constraints

- `1 <= n <= 10^5`
- `0 <= p <= n - 1`
- `0 <= banned.length <= n - 1`
- `0 <= banned[i] <= n - 1`
- `1 <= k <= n`
- `banned[i] != p`
- All values in `banned` are distinct.
