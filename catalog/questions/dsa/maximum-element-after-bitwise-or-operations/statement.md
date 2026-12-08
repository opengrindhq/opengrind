You are given an array `a` of `n` integers, indexed from 0. You may repeat this operation any number of times: pick an index `i` with `2 <= i <= n - 1` and set `a[i]` to `a[i] | a[i - 2]`, where `|` is bitwise OR.

Return the largest value that any element of the array can hold after zero or more operations.

## Constraints

- `1 <= n <= 10^5`
- `1 <= a[i] <= 2^30`
