You are given two square grids of 0s and 1s, `mat` and `target`, both with side length `n`.

A quarter turn turns the whole grid clockwise by 90 degrees. The top row becomes the right column, the right column becomes the bottom row, and so on.

<figure data-figure="question"></figure>

Return `true` if some number of quarter turns, including zero, makes `mat` equal to `target`. Otherwise return `false`.

## Constraints

- `1 <= n <= 10`
- `mat` and `target` each have `n` rows of `n` values
- every value in `mat` and `target` is 0 or 1
