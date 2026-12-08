## Try every chain of pairs

Let a pair of positions `(i, j)` be the last pair of a choice. Any earlier pair `(p, q)` with `p < i` and `q < j` can come before it. So the best score ending at `(i, j)` is its product, plus the best score ending at some such earlier pair, or just the product when that is better. Compute this for every cell and take the largest.

This is correct, but each cell scans every earlier cell. That is O(n² × m²) time and O(n × m) space, which is far too slow at 500 values each.

## Fill a table over prefixes

Let `best[i][j]` be the best score using the first `i` values of `nums1` and the first `j` values of `nums2`. A cell has three options. Skip `nums1[i-1]`. Skip `nums2[j-1]`. Or use both as the last pair, which adds `nums1[i-1] × nums2[j-1]` to the best score that fits before them. If that earlier score is negative, starting fresh is better, so use zero instead.

Take `[1, 4, -3]` and `[5, -2, 2]`. The rows are prefixes of `nums1` and the columns are prefixes of `nums2`:

| | 5 | -2 | 2 |
|---|---|---|---|
| 1 | 5 | 5 | 5 |
| 4 | 20 | 20 | 20 |
| -3 | 20 | 26 | 26 |

The bottom-right cell is 26. It pairs -3 with -2, which adds 6 to the best score of the prefixes before them, 20 (that is 4 × 5). Each cell reads only cells already filled, so the table is O(n × m) time and space.
