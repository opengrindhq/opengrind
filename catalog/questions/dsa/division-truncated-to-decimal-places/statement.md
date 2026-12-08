Given three integers `x`, `y` and `n`, return the value of `x / y` as a string with exactly `n` digits after the decimal point.

Cut the result off after `n` digits. Do not round. Keep trailing zeros so the string has exactly `n` digits after the point. If the value is negative, put a minus sign in front of it. If the cut-off value is zero, print no minus sign.

## Constraints

- `-10^8 <= x <= 10^8`
- `-10^8 <= y <= 10^8`, and `y` is not zero
- `1 <= n <= 10^4`
- The answer always has at least one digit before the decimal point.
