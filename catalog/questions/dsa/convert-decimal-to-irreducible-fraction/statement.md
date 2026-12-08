You are given a positive real number as two strings. The first string is the integer part, with 1 to 8 digits. The second string is the fractional part, always exactly 8 digits, so the number 0.5 is written as 50000000. Leading zeros can appear in either string.

Return the simplest fraction equal to the number: two integers A and B, where A divided by B is exactly the number, and A and B share no common factor other than 1. Return them as the list [A, B].

## Constraints

- `integer_part` is 1 to 8 digits, with no sign.
- `fractional_part` is exactly 8 digits.
- The number is greater than zero and less than 90000001, so the combined top number stays under 2^53.
