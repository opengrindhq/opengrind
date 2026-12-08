A string is *valid* when it uses only the letters `a`, `b` and `c`, and no two neighbouring letters are the same. For example `aba` and `cac` are valid, while `aa` and `abba` are not.

Take every valid string of length `n`, and sort them in alphabetical (dictionary) order.

Return the `k`-th string in that sorted list, counting from 1. If there are fewer than `k` valid strings of length `n`, return the empty string.

## Constraints

- `1 <= n <= 10`
- `1 <= k <= 100`
