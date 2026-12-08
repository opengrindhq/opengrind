## Group by diagonal difference, sort each, write back

Moving one step down and to the right from cell `(r, c)` reaches `(r + 1, c + 1)`. The row and column each increase by 1, so their difference `(r + 1) - (c + 1) = r - c` remains constant. This means every diagonal is uniquely indexed by the integer key `k = r - c`.

We can solve the problem in three steps:
1. Traverse the matrix and group elements by key `r - c` into separate lists.
2. Sort each list in descending order so that the smallest values sit at the end.
3. Traverse the matrix in row-major order again, popping the last element from the list corresponding to `r - c` and placing it into `(r, c)`.

Walk through the first example, where `mat = [[3, 6, 2], [9, 1, 8], [4, 7, 5]]`:

- `r - c = 2`: cell `(2, 0)` with value `4`, sorted to `[4]`.
- `r - c = 1`: cells `(1, 0)` and `(2, 1)` with values `[9, 7]`, sorted to `[7, 9]`.
- `r - c = 0`: cells `(0, 0)`, `(1, 1)`, and `(2, 2)` with values `[3, 1, 5]`, sorted to `[1, 3, 5]`.
- `r - c = -1`: cells `(0, 1)` and `(1, 2)` with values `[6, 8]`, sorted to `[6, 8]`.
- `r - c = -2`: cell `(0, 2)` with value `2`, sorted to `[2]`.

Writing each sorted sequence back into its diagonal yields:
`[[1, 6, 2], [7, 3, 8], [4, 9, 5]]`.

### Complexity

- **Time Complexity:** An `m x n` grid has `m + n - 1` diagonals, each of length at most `min(m, n)`. Sorting a diagonal of length `L` takes `O(L log L)` time. Summed across all diagonals, the total sorting time is `O(m * n * log(min(m, n)))`. The grouping and reassembly passes each take `O(m * n)`.
- **Space Complexity:** Storing all `m * n` values in lists requires `O(m * n)` auxiliary space.
