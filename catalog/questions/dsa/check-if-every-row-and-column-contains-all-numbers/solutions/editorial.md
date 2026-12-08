## Check seen values per line

An `n * n` matrix is valid if each of its `n` rows and each of its `n` columns contains a permutation of the integers `1` through `n`. Because the values are guaranteed to be in the range `[1, n]`, a row or column of length `n` contains all integers from `1` to `n` if and only if it contains no duplicate values.

We can iterate through each line index `i` from `0` to `n - 1`. For each `i`, we simultaneously verify row `i` and column `i` using two tracking sets or boolean arrays of size `n + 1`. If we encounter any repeated value in row `i` or column `i`, we immediately return `false`. If all rows and columns complete without finding duplicates, we return `true`.

On the first example, with `matrix = [[2, 1], [1, 2]]` and `n = 2`:

| Line `i` | Row elements | Row valid? | Column elements | Column valid? |
|---|---|---|---|---|
| 0 | `[2, 1]` | Yes | `[2, 1]` | Yes |
| 1 | `[1, 2]` | Yes | `[1, 2]` | Yes |

Both rows and both columns contain no duplicates and cover `{1, 2}`, so the function returns `true`.

### Complexity

- **Time:** `O(n^2)`, where `n` is the dimension of the matrix. We visit each of the `n^2` cells a constant number of times.
- **Space:** `O(n)` auxiliary space to track seen values for the current row and column.
