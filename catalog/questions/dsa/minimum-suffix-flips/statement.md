You are given a binary string `target` of length `n`. You also have a string `s` of the same length, which starts as all zeros.

In one operation, you choose an index `i` from `0` to `n - 1` and invert every bit from index `i` to the end of `s`. Each `0` there becomes `1`, and each `1` becomes `0`. The bits before index `i` stay as they are.

Return the fewest operations that turn `s` into `target`. If `target` is all zeros, the answer is `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= target.length <= 10^5`
- `target` contains only the characters `0` and `1`.
