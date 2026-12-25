You are given a string `expression` that joins one or more fractions with `+` or `-` signs. Each fraction is a positive integer, a slash, and another positive integer, such as `3/8`. The first fraction may have a `-` in front of it or no sign at all. Every other fraction has a `+` or `-` in front of it. The string has no spaces.

Add and subtract the fractions from left to right. Return the total as a fraction in the same format, with a minus sign in front when it is negative. Reduce the total so its top and bottom share no common factor other than 1. If the total is an integer, write it over `1`. If it is zero, return `0/1`.

<figure data-figure="question"></figure>

## Constraints

- The expression holds between 1 and 10 fractions.
- Every top and bottom number is between 1 and 10.
- Every fraction in the input is already irreducible. Its top can be larger than its bottom.
- The top and bottom of the total fit in a 32-bit signed integer.
