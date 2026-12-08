## Check every group

Start from each of the `n` tiles in turn. Its group is the `k` tiles from there going round the ring, and it has `k - 1` neighbour pairs. If every pair differs, the group counts. Checking the pairs one by one is correct and easy to write, but each group can cost up to `k` steps. That is O(n·k) time and O(1) space, which is too slow when both `n` and `k` are large.

## Walk the ring once, tracking the alternating run

Look at each neighbour pair as either different or the same. A group of `k` tiles alternates exactly when the last `k - 1` pairs before its end are all different. So keep one number: how many tiles in a row, ending at the current tile, alternate with their predecessor. When the next pair matches, that number resets to 1. When it reaches `k`, the group that ends here counts.

Walk the ring once, and go on for `k - 1` tiles past the end, so that groups which wrap around the seam are seen whole. Every step does a fixed amount of work, so the total is O(n + k) time and O(1) space.

Walk-through on `colors = [0, 0, 1, 0, 1, 1, 0, 1]` with `k = 4`. The run grows as the colours alternate. At tile 4 it reaches 4, so the group starting on tile 1 counts. Tile 5 matches tile 4, so the run resets to 1. At tile 8, which is tile 0 after the wrap, the run reaches 4 again, so the group starting on tile 5 counts. The answer is 2.
