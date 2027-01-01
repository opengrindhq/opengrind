Given three integers `x`, `y` and `n`, divide `x` by `y`. Return the result as a string with exactly `n` digits after the decimal point.

<figure data-figure="question"></figure>

- Cut the result off after `n` digits. Do not round.
- If the division ends sooner, fill up with zeros.
- Write at least one digit before the point, so a half is `0.5`.
- Put a minus sign in front if the result is negative. If every digit left after the cut is zero, leave the sign out.

## Constraints

- `-10^8 <= x <= 10^8`
- `-10^8 <= y <= 10^8`, and `y` is not zero
- `1 <= n <= 10^4`
