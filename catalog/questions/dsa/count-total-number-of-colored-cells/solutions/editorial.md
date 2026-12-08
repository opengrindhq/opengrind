## Simulate every minute

Keep the set of blue cells. Each minute, find every empty cell that shares a side with a blue cell, paint them all, and repeat for `n` minutes. The answer is the size of the set.

This follows the rule exactly, so it's correct. But each minute touches every blue cell again, and the blue area grows with the square of the time. The total work is O(n³) time and O(n²) space. It's far too slow for `n` near 10^5.

## Add each minute's new cells

Each cell is painted at the minute equal to its number of steps from the first cell, plus one. So the new cells in minute `t` are the ones exactly `t - 1` steps away. There are 4 × (t − 1) of them, for `t` from 2 on.

Start the total at 1 and add that count for each minute. This is O(n) time and O(1) space.

## Closed form

Adding those counts for `t` from 2 to `n` gives the total in one step: n² + (n − 1)², which equals 2n² − 2n + 1. The answer is computed directly in O(1) time.

Walk through `n = 3`. Minute 1 paints 1 cell. Minute 2 adds 4 × 1 = 4 cells. Minute 3 adds 4 × 2 = 8 cells. The total is 1 + 4 + 8 = 13, and the formula gives 2 × 9 − 6 + 1 = 13.

The answer can reach about 2 × 10^10, so the total must be a 64-bit integer.
