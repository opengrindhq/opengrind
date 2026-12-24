Write a class `Vector2D` that returns the values of a 2D vector one at a time. The 2D vector, `vec`, is a list of rows, and each row is a list of integers.

- `Vector2D(vec)` makes the iterator for `vec`.
- `next()` returns the next value and moves past it.
- `has_next()` returns true if at least one value is left to return, and false otherwise. It uses up no value.

The values come out row by row from the first row, and left to right within a row. Rows can have different lengths. A row may be empty, and so may `vec` itself. An empty row gives no values.

A test's first call makes the `Vector2D`. Then it calls its methods in order and checks what each call returns. It calls `next` only when a value is left, but it may do so without calling `has_next` first. The picture below shows the rows of the first example, and a box for the value each call of `next` returns.

<figure data-figure="question"></figure>

## Constraints

- `0 <= vec.length <= 200`
- `0 <= vec[i].length <= 500`
- `-500 <= vec[i][j] <= 500`
- At most `10^5` calls in all are made to `next` and `has_next`.
