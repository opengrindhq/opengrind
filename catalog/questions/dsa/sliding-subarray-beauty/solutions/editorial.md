## Sort the negatives of every run

For each run of `k` values, collect its negative values, sort them, and read the one at position `x`. If the run has fewer than `x` negatives, its beauty is 0. This is correct, because the ranking is exactly the sorted list of negatives, repeats included. It is slow, though, because every run is sorted from scratch. Each run costs `O(k log k)` time, and there are `n - k + 1` runs, so the total is `O(n * k log k)` time and `O(k)` space. It is too slow for the largest inputs.

## Tally each value, then walk the negative tallies

Every negative value is between -50 and -1, so there are only fifty possible answers. Keep a tally for each value from -50 to 50 that counts how many copies sit in the current run. Moving the run one place right adds one tally (the value that arrives) and removes one (the value that leaves). For each run, walk the negative tallies from -50 upward, adding them up. The first value where the running total reaches `x` is the beauty. If the total never reaches `x`, the beauty is 0.

It is correct because the walk visits negative values in ascending order, and each tally counts copies. The running total is the number of negatives at or below that value, so the first value that reaches `x` is exactly the x-th smallest.

Time is `O(n * 50)`, which is linear in `n`, and space is `O(1)` for the tallies, apart from the output list.

On the first example, `nums = [-7, 2, -1, -7, 5, -3]`, `k = 3`, `x = 2`:

| Run | Change from the previous run | Negative tallies | Beauty |
|---|---|---|---|
| Positions 0 to 2 `[-7, 2, -1]` | Start with the first three values | -7 once, -1 once | -1 |
| Positions 1 to 3 `[2, -1, -7]` | Add -7, remove -7 | -7 once, -1 once | -1 |
| Positions 2 to 4 `[-1, -7, 5]` | Add 5, remove 2 | -7 once, -1 once | -1 |
| Positions 3 to 5 `[-7, 5, -3]` | Add -3, remove -1 | -7 once, -3 once | -3 |

In the last run, the walk meets -7 first (running total 1), then -3 (running total 2, which reaches `x`), so the beauty is -3. The output is `[-1, -1, -1, -3]`.
