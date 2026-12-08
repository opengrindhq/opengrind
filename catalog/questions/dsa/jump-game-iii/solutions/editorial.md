## Visit each cell once

Think of every cell as a point. From cell `i` there are at most two jumps out: right to `i + arr[i]` and left to `i - arr[i]`. A jump that lands outside the row does not exist. The question becomes: starting at `start`, can you reach a cell that holds `0`?

Walk outward from the start. Keep a mark on every cell you have reached. When you take a cell off the frontier, check whether it holds `0`. If it does, the answer is true. Otherwise, look at its two landing cells. Skip any that are outside the row or already marked. Mark the rest and add them to the frontier.

Each cell is marked once and looked at once, and each look does two checks. The work is O(n) time and O(n) space for the marks and the frontier.

On the first example, `arr = [1, 0, 2]` from index 2:

| Visit | Cell | Value | Jumps to | New cells |
|---|---|---|---|---|
| 1 | 2 | 2 | 4 (outside), 0 | 0 |
| 2 | 0 | 1 | 1, -1 (outside) | 1 |
| 3 | 1 | 0 | stop | answer true |

Cell 1 holds the zero, so the answer is true.

Without the marks, a pair of cells that jump to each other would keep the walk going forever. With them, the walk ends when every reachable cell has been seen.
