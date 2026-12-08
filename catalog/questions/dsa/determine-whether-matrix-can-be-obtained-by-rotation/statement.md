You are given two square grids of 0s and 1s, `mat` and `target`, both with the same side length `n`.

A quarter turn rotates a grid clockwise by 90 degrees. Each cell moves to where a clockwise turn sends it, so the top row becomes the right column, and so on.

Return `true` if `mat` can be made equal to `target` by some number of quarter turns, including zero. Return `false` otherwise.

## Constraints

- `1 <= n <= 10`
- `mat.length == n` and every row of `mat` and `target` has `n` values
- every value in `mat` and `target` is 0 or 1
