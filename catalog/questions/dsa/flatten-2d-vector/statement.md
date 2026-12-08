Design an iterator over a 2D vector. It hands out the values row by row, and left to right within each row. Rows with nothing in them are passed over.

Implement the class `Vector2D`:

- `Vector2D(vec)` starts an iterator over the 2D vector `vec`.
- `next()` returns the next value and moves forward one step. You may assume every call to `next` is made only while a value is left.
- `has_next()` returns `true` if a value is left, and `false` otherwise.

## Constraints

- `0 <= vec.length <= 200`
- `0 <= vec[i].length <= 500`
- `-500 <= vec[i][j] <= 500`
- At most `10^5` calls in all are made to `next` and `has_next`.
