You are given a string `expression` that joins fractions with `+` or `-` signs. Each fraction is a whole number, a slash, and another whole number, such as `3/8`. Only the first fraction may lack a sign, and it may be negative. The string has no spaces.

Add and subtract the fractions from left to right. Return the total as a fraction in the same format, with a minus sign in front when the total is negative. Reduce the total so its top and bottom share no common factor other than 1. A total that is an integer is written with a bottom of `1`. A total of zero is written as `0/1`.

## Constraints

- The expression holds between 1 and 10 fractions.
- Every top and bottom number is between 1 and 10.
- Every fraction in the input is already irreducible, so none of them can be simplified.
- The top and bottom of the total fit in a 32-bit signed integer.
