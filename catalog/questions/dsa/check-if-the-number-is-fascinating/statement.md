You are given an integer `n` with exactly three digits.

Write `n`, then `2 * n`, then `3 * n`, one after another, as one joined number. For `n = 327` the three numbers are 327, 654 and 981, and they join to 327654981.

<figure data-figure="question"></figure>

Call `n` **fascinating** if the joined number contains each digit from 1 to 9 exactly once and no 0. So it must have exactly nine digits.

Return `true` if `n` is fascinating, and `false` otherwise.

## Constraints

- `100 <= n <= 999`
