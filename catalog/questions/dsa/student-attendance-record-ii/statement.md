A student's days are written as a string of three letters: `A` for absent, `L` for late and `P` for present.

A record is good when both of these hold:

- It has fewer than two `A` days.
- It never has three `L` days in a row.

Given a number `n`, count the good records that are exactly `n` days long. Since the count may be huge, give the result modulo 10^9 + 7.

## Constraints

- `1 <= n <= 10^5`
