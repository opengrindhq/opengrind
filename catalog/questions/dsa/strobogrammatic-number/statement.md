You are given a number as a string of digits, `num`. Turn the whole number upside down, a half turn, as if you rotated the page it is written on.

After the turn, `0`, `1` and `8` read the same, `6` reads as `9`, and `9` reads as `6`. The other digits, `2`, `3`, `4`, `5` and `7`, can't be read as a digit.

Return `true` if the turned number reads exactly as `num` does, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num.length <= 50`
- `num` contains only the digits `0` to `9`.
- `num` has no leading zero, unless it is exactly `0`.
