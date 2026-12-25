You are given a positive number as two strings. `integer_part` holds the 1 to 8 digits before the decimal point. `fractional_part` holds the digits after it, always exactly 8, so 0.5 is written as `"0"` and `"50000000"`. Either string can start with zeros.

Return the simplest fraction equal to the number, as the list `[A, B]`. A and B are positive integers, A divided by B is exactly the number, and they share no common factor other than 1. If the number is an integer, B is 1.

<figure data-figure="question"></figure>

## Constraints

- `integer_part` is 1 to 8 digits, with no sign.
- `fractional_part` is exactly 8 digits.
- The number is greater than zero and less than 90000001, so A and B are always below 2^53.
