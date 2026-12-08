## Try every run

Pick a start and an end, then add up the values between them. Do that for every start, and keep the longest run whose sum is `k`. With `n` values there are about `n^2 / 2` runs, so this is O(n^2) time and O(1) space. For 200,000 values that is far too many sums.

## Running totals with first positions

Let `total` be the sum of all values up to position `i`. A run from just after position `j` up to `i` sums to `k` exactly when the total at `j` equals `total - k`. So at each position, look for `total - k` among the totals seen before, and record the gap `i - j`.

Keep only the earliest position for each total. An earlier position makes the run longer, and a later one can never beat it. Start with total 0 at position -1, so a run that begins at the first value is counted.

Walk through the first example, `nums = [2, 2, -4, 6, 1]` and `k = 4`:

| Position | Value | Total | Look for (total - k) | Earliest spot | Run length | Best |
|---|---|---|---|---|---|---|
| 0 | 2 | 2 | -2 | none | - | 0 |
| 1 | 2 | 4 | 0 | -1 | 2 | 2 |
| 2 | -4 | 0 | -4 | none | - | 2 |
| 3 | 6 | 6 | 2 | 0 | 3 | 3 |
| 4 | 1 | 7 | 3 | none | - | 3 |

At position 2 the total 0 is not stored again, because 0 already appeared at position -1. The answer is 3, the run `2, -4, 6`.

This takes O(n) time and O(n) space for the lookup table.
