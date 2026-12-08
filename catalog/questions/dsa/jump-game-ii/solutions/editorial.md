## Try every earlier cell

Let `fewest[j]` be the fewest jumps needed to reach cell `j`. Cell 0 needs none. For each later cell `j`, look at every earlier cell `i` that can jump to `j` (that is, `i + nums[i] >= j`), and keep the smallest `fewest[i] + 1`.

This is correct. It takes O(n²) time and O(n) space. At 10,000 cells that is about 50 million checks, far more work than the linear scan below needs, so it is only a first step toward the answer.

## Keep the furthest reach

Think of the cells in blocks. Block 0 is cell 0. The cells reachable with one jump form the next block, and so on. The answer is the number of blocks needed to reach the last cell.

Scan the cells from left to right and keep two numbers. `reach` is where the current block ends. `edge` is the furthest cell any scanned cell can jump to. When the scan arrives at `reach`, the block is finished, so spend one jump and let `reach` become `edge`. Each cell is looked at once: O(n) time, O(1) space.

Walk through `nums = [1, 3, 1, 2, 1, 1]`:

| Cell scanned | Its furthest jump | `edge` | `reach` after | Jumps |
|---|---|---|---|---|
| 0 (value 1) | 1 | 1 | 1 | 1 |
| 1 (value 3) | 4 | 4 | 4 | 2 |
| 2 (value 1) | 3 | 4 | 4 | 2 |
| 3 (value 2) | 5 | 5 | 4 | 2 |
| 4 (value 1) | 5 | 5 | 5 | 3 |

The scan stops before the last cell, so the answer is 3.
