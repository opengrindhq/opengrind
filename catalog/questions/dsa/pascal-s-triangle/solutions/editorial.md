## Compute every entry from a formula

The entry in row `i`, column `j` (both counted from 0) is the number of ways to choose `j` items from `i`, written C(i, j). Python's `comb` computes it directly, so each row is a list of those values.

This is correct. Each entry takes O(n) work to compute, and there are O(n^2) entries, so it takes O(n^3) time and O(n^2) space. At 30 rows that is a few thousand steps.

## Build each row from the row above

Start each new row with 1s, one more than the row above. Then fill each middle entry by adding the two entries directly above it. Those two are already finished, because they come from the previous row.

Each entry is computed once, so it takes O(n^2) time and O(n^2) space to keep the rows.

On the example with `num_rows = 4`, the fourth row starts as `[1, 1, 1, 1]`. Its second entry is `1 + 2 = 3`, from the 1 and the 2 above it in row three. Its third entry is `2 + 1 = 3`, from the 2 and the 1 above it. The row is `[1, 3, 3, 1]`.
