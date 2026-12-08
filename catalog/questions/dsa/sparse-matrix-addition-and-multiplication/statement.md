Build a class named SparseMatrix for a matrix that holds only a few nonzero values. Rows and columns are numbered from 0.

The constructor takes `rows`, `cols` and `entries`. Each entry is a triple `[row, col, value]` for one nonzero position. Every position not listed is zero.

`add(other)` takes a matrix of the same size as this one, given as triples, and returns the sum as triples.

`multiply(other, other_cols)` takes a matrix with as many rows as this matrix has columns, given as triples, and with `other_cols` columns. It returns the product as triples.

Both methods return only the positions whose result is nonzero, as `[row, col, value]` triples sorted by row, then by column. Neither method changes the stored matrix, so each call works from the entries given to the constructor.

## Constraints

- `1 <= rows <= 1000`, `1 <= cols <= 1000` and `1 <= other_cols <= 1000`.
- Each matrix has at most `20000` entries.
- Each value is an integer from `-1000` to `1000`, and is never zero.
- Each position appears at most once in a matrix. Entries can come in any order.
- In `add`, `other` has the same `rows` and `cols` as this matrix. In `multiply`, `other` has `cols` rows and `other_cols` columns.
- Every sum and every product fits in a 32-bit signed integer.
