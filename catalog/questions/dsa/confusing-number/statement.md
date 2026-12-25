You are given an integer `n`. Turn the whole number upside down, a half turn, as if you rotated the page it is written on.

After the turn, `0`, `1` and `8` read the same, `6` reads as `9`, and `9` reads as `6`. The other digits, `2`, `3`, `4`, `5` and `7`, can't be read as a digit.

Zeros at the front of the turned number are dropped.

Return `true` if `n` is confusing: every digit can be turned, and the turned number is different from `n`. Otherwise return `false`.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n < 10^9`
