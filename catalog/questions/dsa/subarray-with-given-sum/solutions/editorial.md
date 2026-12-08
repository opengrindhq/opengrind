## Try every run

For each start position, add the values one at a time and check every end. The first run that hits the target is the answer. This is correct, and it is simple to write. But there are about 5 billion runs for 100,000 values, so it is O(n^2) time, O(1) space.

## Running totals and a map of first positions

Keep the running total of the values so far. The run from position `k` to position `e` adds up to the target exactly when the running total after `e` minus the running total before `k` equals the target. So at each end, the question is whether an earlier running total equals the current total minus the target.

Store each running total in a map, with the position where it first appeared. Starting with 0 at position 0 covers runs that begin at the first value. Look up before storing the current total, so the run is never empty.

On the first example, `nums = [1, 2, 3, 4, 5]` with `target = 9`:

| End | Value | Running total | Total minus 9 | Found in map? |
|---|---|---|---|---|
| 0 | 1 | 1 | -8 | no; store 1 at position 1 |
| 1 | 2 | 3 | -6 | no; store 3 at position 2 |
| 2 | 3 | 6 | -3 | no; store 6 at position 3 |
| 3 | 4 | 10 | 1 | yes, at position 1 |

The answer is `[1, 3]`: the values 2, 3 and 4.

Each value is read once, and each lookup or store takes constant time on average, so this is O(n) time. The map can hold one entry per value, so it is O(n) space.
