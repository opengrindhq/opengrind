Count the `d`-digit numbers that follow a fixed pattern of allowed digits and whose remainder is exactly `f` when divided by `e`.

Positions run from `1` (the leftmost digit) to `d`. Position `k` is called prime when `k` is a prime number, so position 1 is not prime. The rules are:

- A prime position takes a digit from `2`, `3`, `5` or `7`.
- Any other position takes a digit from `0`, `1`, `4`, `6`, `8` or `9`.
- The first digit can't be `0`.

A number's value is its digits read as one decimal number. Return the count of numbers that meet the pattern and have remainder `f` when divided by `e`, reduced modulo `10^9 + 7`.

## Constraints

- `1 <= d <= 2000`
- `1 <= e <= 100`
- `0 <= f < e`
