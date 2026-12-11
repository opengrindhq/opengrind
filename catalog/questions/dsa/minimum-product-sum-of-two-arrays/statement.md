You are given two integer arrays `a` and `b` of the same length `n`. Every value is a whole number (zero or more).

You may put the values of `a` in any order you like. `b` stays exactly as it is.

Once `a` is in its new order, its product sum with `b` is `a[0] * b[0] + a[1] * b[1] + ... + a[n - 1] * b[n - 1]`.

Return the smallest product sum you can get over all orders of `a`.

## Constraints

- `1 <= n <= 10^5`
- `a.length == b.length == n`
- `0 <= a[i], b[i] <= 10^4`
- The answer can be as large as `10^13`, more than a 32-bit integer holds.
