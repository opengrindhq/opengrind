You are given a string `s` made only of the digits `1` to `9`.

Look at each pair of neighbouring characters, from left to right. The pair at positions `i` and `i + 1` is valid when both of these hold:

- The two digits are different.
- Each digit appears in the whole string exactly as many times as its own value. A `4` must appear four times, and a `1` must appear once.

Return the first valid pair as a two-character string. If no pair is valid, return an empty string.

## Constraints

- `2 <= s.length <= 100`
- `s` contains only the digits `1` to `9`.
