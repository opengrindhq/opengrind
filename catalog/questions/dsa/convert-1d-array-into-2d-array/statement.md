You are given a list of integers `original`, and two integers `m` and `n`. Build a grid with `m` rows and `n` columns that uses every element of `original`, in order, exactly once. Values may repeat.

Fill the grid row by row. The first `n` elements make the top row, the next `n` elements make the second row, and so on.

<figure data-figure="question"></figure>

Return the grid as a list of rows. If the list has too few or too many elements to fill it exactly, return an empty list.

## Constraints

- `1 <= original.length <= 5 * 10^4`
- `1 <= original[i] <= 10^5`
- `1 <= m, n <= 4 * 10^4`
