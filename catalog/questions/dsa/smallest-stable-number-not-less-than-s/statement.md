You are given a string `digits` of decimal digits and an integer `k`. The string has `n` characters, and its first digit is not `0`.

A string of length `n` is stable when its digits repeat with period `k`: for every position `i` from 0 to `n - 1`, the digit at `i` equals the digit at `i mod k`.

Return the smallest stable string of length `n` whose value is at least the value of `digits`. Both strings have length `n`, so you can compare them digit by digit from the left. A stable answer always exists.

## Constraints

- `1 <= k <= digits.length <= 10^5`
- `digits` contains only the characters `0` to `9`, and its first character is not `0`.
