## Check every cell

Look at each cell in turn and stop as soon as one holds the target. This is always correct, whatever the grid looks like. It ignores the two rules about order, though, and the task asks for a time that depends on the order. At 100 by 100 cells it is quick in practice, but it does not meet the required bound: O(m * n) time, O(1) space.

## Binary search over the flat grid

The two rules mean the grid, read row by row, is one sorted list of `m * n` values. Position `p` in that list is row `p // n` and column `p % n`, so you never need to build the list.

Start with the whole range, positions `0` to `m * n - 1`. Look at the middle position. If its value is the target, return true. If it is smaller, the target must lie after it; if larger, before it. Shrink the range to that side and repeat. When the range is empty, the target is not there.

Take the grid `[[2, 4, 6], [8, 9, 12], [15, 20, 21]]` with target `10`. The positions run from 0 to 8. Position 4 holds 9, which is smaller, so the range becomes 5 to 8. Position 6 holds 15, which is larger, so the range becomes 5 to 5. Position 5 holds 12, which is larger, so the range is empty. The answer is false.

Each step halves the range, so the time is O(log(m * n)). Only a few variables are kept, so the space is O(1).
