You are given two integer arrays, `a` and `b`, of the same length `n`. Every value is zero or more.

You may put the values of `a` in any order. `b` stays exactly as it is. Then multiply the two values at each position and add up the products. This sum is the product sum: `a[0] * b[0] + a[1] * b[1] + ... + a[n - 1] * b[n - 1]`.

<figure data-figure="question"></figure>

Return the smallest product sum that any order of `a` can give. Values may repeat in either array.

## Constraints

- `1 <= n <= 10^5`
- `a.length == b.length == n`
- `0 <= a[i], b[i] <= 10^4`
- The answer can be as large as `10^13`, more than a 32-bit integer holds.
