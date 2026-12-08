## Check every pair

Try every pair of positions `p < q` and keep the widest one where `nums[p]` is no bigger than `nums[q]`. This is correct and easy to check. It takes O(n²) time, because there are about n²/2 pairs, and O(1) space. At 50,000 positions that is over a billion comparisons.

## Keep the starts, then scan from the right

Some left positions can never help. If an earlier position holds a value no bigger than a later one, it makes a wider ramp that reaches everything the later one reaches. So a position is only worth keeping as a start when its value is lower than every value before it.

Those starts fall in value as their positions rise. Keep them in a list. Then walk the array from the right. For each position `q`, the kept starts with a value no bigger than `nums[q]` form a ramp. Pair `q` with the farthest-left of them, record the spread, and drop that start: a position further left, which the scan reaches later, would only pair with it at a smaller spread.

On `[5, 3, 6, 1, 4, 2]`, the kept starts are positions 0 (value 5), 1 (value 3) and 3 (value 1). Positions 2, 4 and 5 are not lower than everything before them.

- Position 5 (value 2): start 3 (value 1) fits, spread 2. Drop it.
- Position 4 (value 4): start 1 (value 3) fits, spread 3. Drop it.
- Position 3 (value 1): start 0 (value 5) does not fit.
- Position 2 (value 6): start 0 (value 5) fits, spread 2.

The best spread is 3, from positions 1 and 4.

Each array is read twice, once to keep starts and once to scan, so this takes O(n) time and O(n) space for the list of starts.
