## Try every path

Each jump has eight choices, so `k` jumps make `8^k` sequences. For each sequence, follow the jumps and stop at the first one that leaves the board. Count the sequences that never leave, and divide by `8^k`. This is correct, and it is fine for a few jumps. For 100 jumps it cannot finish, because there are far too many sequences: O(8^k) time, O(k) space for the recursion.

## Track the chance of each square

Think of a grid of chances. Before any jump, the knight is on its start square with chance 1 and every other square has chance 0. For each jump, a square with chance `p` sends `p / 8` to each of its valid targets. The share aimed off the board simply disappears. After `k` jumps, add up the whole grid.

This works because the chance of being on a square after a jump depends only on the chances after the jump before. The path that led there does not matter, so the grid holds everything needed.

Walk through example 1: `n = 3`, `k = 1`, starting in the corner `(0, 0)`. The grid starts with 1 on `(0, 0)`. Of its eight jumps, only `(1, 2)` and `(2, 1)` land on the board. Each gets `1 / 8`. The total is `2 / 8 = 0.25`.

Cost: each jump visits all `n` by `n` squares and tries eight moves from each, so O(k · n²) time and O(n²) space. For `n = 25` and `k = 100` that is about 500,000 steps.
