## Collect and sort each window

For each valid top-left corner `(r, c)` where `0 <= r, c < n - 2`, gather all nine numbers within the `3 x 3` window into a list. Sorting this 9-element list places the largest number at the end, which can then be written to `result[r][c]`.

Sorting a fixed-size list of 9 elements takes O(1) time per window. With `(n - 2)²` such windows, the overall time is O(n²), with O(1) auxiliary space beyond the output matrix. While correct, sorting does extra work that a running maximum avoids.

## Direct maximum over 3x3 window

A cleaner approach directly tracks the maximum value across the nine cells. For every output coordinate `(r, c)`:
1. Initialize a variable `mx = 0`.
2. Iterate `dr` from 0 to 2 and `dc` from 0 to 2.
3. Update `mx = max(mx, grid[r + dr][c + dc])`.
4. Assign `result[r][c] = mx`.

Walk through the 4x4 matrix from the first example:

| Output cell `(r, c)` | Rows covered | Columns covered | Cells inspected | Maximum |
|---|---|---|---|---|
| `(0, 0)` | `0..2` | `0..2` | `1, 2, 3, 5, 6, 7, 9, 1, 2` | 9 |
| `(0, 1)` | `0..2` | `1..3` | `2, 3, 4, 6, 7, 8, 1, 2, 3` | 8 |
| `(1, 0)` | `1..3` | `0..2` | `5, 6, 7, 9, 1, 2, 4, 5, 6` | 9 |
| `(1, 1)` | `1..3` | `1..3` | `6, 7, 8, 1, 2, 3, 5, 6, 7` | 8 |

The resulting matrix is `[[9, 8], [9, 8]]`.

The output dimensions are `(n - 2) x (n - 2)`. Computing each of the `(n - 2)²` values requires exactly 9 comparisons. Thus, the time complexity is O(n²) and the auxiliary space complexity is O(1).
