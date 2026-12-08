## Try every order of ends

On each turn there are two choices, the front or the back. Try both, recurse on the rest, and keep the better total. This is correct, because every sequence of choices is tried. It is O(2^m) time: each turn doubles the work. Even m = 25 means tens of millions of calls, so this only suits very small inputs.

## Keep the best score for each front count

After `t` turns, the values still in `nums` form one unbroken block. Which block it is depends only on how many values were taken from the front, say `i`. The back count is then `t - i`. So two different routes with the same `i` leave the same block, and only the better score needs to be kept.

Let `best[i]` be the top score so far with `i` values taken from the front. For the next turn with multiplier `x`, a route at `i` can take the value at position `i` from the front, moving to `i + 1`, or the value at position `n - 1 - (t - i)` from the back, staying at `i`. Build the next row from the current one, and keep the maximum of the entries that reach each `i`.

Walk through example 1, `nums = [2, 5, -1]`, `multipliers = [3, -2]`:

| After turn | Front count 0 | Front count 1 | Front count 2 |
|---|---|---|---|
| start | 0 | | |
| turn 0 (×3) | -3 (took -1 from the back) | 6 (took 2 from the front) | |
| turn 1 (×-2) | -13 | 8 | -4 |

The best final score is 8, from taking 2 from the front on turn 0 and -1 from the back on turn 1.

There are m turns and each has at most m + 1 entries, so the time is O(m^2). Only one row is kept at a time, so the space is O(m). The numbers in `nums` beyond the first m and the last m are never read.
