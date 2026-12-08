You roll a fair six-sided die `n` times and write the results in order, so each roll is a value from 1 to 6.

A sequence of rolls is valid when both rules hold:

- Any two neighbouring rolls have a greatest common divisor of 1.
- If two rolls show the same value, they are at least three positions apart.

Count the valid sequences. Two sequences are different when at least one roll differs.

Return the count modulo `1000000007`.

## Constraints

- `1 <= n <= 10^4`
