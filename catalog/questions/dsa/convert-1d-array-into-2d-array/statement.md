You are given a list of integers `original`, and two integers `m` and `n`. Build a grid with `m` rows and `n` columns that uses every element of `original`, in order, exactly once.

Fill the grid row by row. The first `n` elements make the top row, the next `n` elements make the second row, and so on.

If the elements cannot fill an `m` by `n` grid exactly, return an empty list.

## Constraints

- `1 <= original.length <= 5 * 10^4`
- `1 <= original[i] <= 10^5`
- `1 <= m, n <= 4 * 10^4`
