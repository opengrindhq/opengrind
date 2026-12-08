## Try every subset

A slice is a set of positions with three or more values, whose values are in equal steps. Trying every set of positions and checking each one is correct. But a list of 1,000 values has far more sets of positions than anyone can check, so this only works for about twenty values.

## Count runs ending at each pair

Treat each position `i` as the end of a slice. For each earlier position `j`, the step `d = nums[i] - nums[j]` is fixed. Keep, for every position, a table from step to the number of runs that end there with that step. A run here has two or more values.

For a pair `j < i`, every run that ends at `j` with step `d` can be extended by `nums[i]`. Each extended run has three or more values, so add that count to the answer. The pair itself is also a run of two, so add one to the table entry for `d` at `i`.

Time is O(n²), one table lookup for each pair. Space is O(n²) in the worst case, for the tables.

Take `nums = [1, 3, 5, 7]`. The table shows the runs ending at each position, and the answer so far:

| Position `i` (value) | Earlier `j` (value) | Step `d` | Runs extended | Answer so far | Table at `i` |
|---|---|---|---|---|---|
| 1 (3) | 0 (1) | 2 | 0 | 0 | {2: 1} |
| 2 (5) | 0 (1) | 4 | 0 | 0 | {4: 1} |
| 2 (5) | 1 (3) | 2 | 1 | 1 | {4: 1, 2: 2} |
| 3 (7) | 0 (1) | 6 | 0 | 1 | {6: 1} |
| 3 (7) | 1 (3) | 4 | 0 | 1 | {6: 1, 4: 1} |
| 3 (7) | 2 (5) | 2 | 2 | 3 | {6: 1, 4: 1, 2: 3} |

The answer is 3: the slices `[1, 3, 5]`, `[3, 5, 7]` and `[1, 3, 5, 7]`.
