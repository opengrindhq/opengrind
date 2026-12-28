Build a class `SparseMatrix` for a matrix that is mostly zeros. Rows and columns are numbered from 0.

A matrix is given as a list of triples `[row, col, value]`, one for each nonzero position. Every position not listed is zero.

- `SparseMatrix(rows, cols, entries)` stores a matrix of that size, with `entries` as its triples.
- `add(other)` takes a matrix of the same size, as triples. It returns the sum of the stored matrix and `other`.
- `multiply(other, other_cols)` takes a matrix with `cols` rows and `other_cols` columns, as triples. It returns the stored matrix times `other`.

The cell in row `i` and column `j` of the product comes from row `i` of the stored matrix and column `j` of `other`. Multiply their first numbers, their second numbers, and so on, then add up those products.

Both methods return triples too, sorted by row, then by column. Leave out every position whose result is zero. If the whole result is zero, return an empty list.

Neither method changes the stored matrix.

The picture below shows the multiplication in the third example, with every zero written out.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols, other_cols <= 1000`
- Each matrix has at most 20,000 entries, and may have none.
- Each value given is an integer from -1000 to 1000, and is never zero.
- A position appears at most once in a matrix. Entries can come in any order.
- Every sum and every product fits in a 32-bit signed integer.
