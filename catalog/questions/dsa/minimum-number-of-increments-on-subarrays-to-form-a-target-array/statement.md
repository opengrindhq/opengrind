You have an array `target` of `n` positive integers, and another array of the same length filled with zeros.

In one operation, you choose a contiguous range of positions, which may be a single position. You add 1 to every value of the second array in that range.

Return the fewest operations that turn the zeros into `target`.

The picture below shows the second example, with each value as a column of squares.

<figure data-figure="question"></figure>

## Constraints

- `1 <= target.length <= 10^5`
- `1 <= target[i] <= 10^5`
- Every answer fits in a signed 32-bit integer.
