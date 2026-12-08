You get three whole numbers, `start`, `finish` and `limit`, and a string `s` of digits that stands for a positive whole number.

A number `x` is called powerful when it ends with `s`, meaning `s` is a suffix of `x` (`s` itself qualifies, with nothing in front), and every digit of `x` is at most `limit`.

Return how many powerful numbers lie in the range from `start` to `finish`, both included.

## Constraints

- `1 <= start <= finish <= 10^15`
- `1 <= limit <= 9`
- `s` has no leading zeros, and each of its digits is at most `limit`
- `s` has no more digits than `finish` does
