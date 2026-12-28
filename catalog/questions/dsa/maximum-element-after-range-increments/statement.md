You have an array of `n` zeros. Its positions are numbered from `1` to `n`.

You are given a list `operations`. Each operation is a pair `[l, r]`: add 1 to every element from position `l` to position `r`, both included. Ranges can overlap, and the same pair can appear more than once.

Return the largest value in the array after all the operations. If there are no operations, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100000`
- `0 <= operations.length <= 100000`
- `1 <= l <= r <= n` for every operation `[l, r]`
