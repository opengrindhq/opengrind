You have an array of `n` zeros, numbered from 1 to `n`. You are given a list of operations. Each operation is a pair `[l, r]`, and it adds 1 to every element from position `l` to position `r`, both included.

Apply every operation, and return the largest value in the array after all of them. If there are no operations, every element stays 0.

## Constraints

- `1 <= n <= 100000`
- `0 <= operations.length <= 100000`
- `1 <= l <= r <= n` for every operation `[l, r]`
