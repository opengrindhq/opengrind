You are given `expression`, a string of single digits joined by the operators `+`, `-` and `*`. It has no spaces, starts and ends with a digit, and alternates digits and operators.

<figure data-figure="question"></figure>

Add any number of pairs of parentheses. They decide which operator runs first, but the digits and operators keep their order. Without parentheses, `*` runs before `+` and `-`, as usual.

Return the largest value the expression can have. It can be negative: `0-5` can only be -5.

## Constraints

- `expression` has an odd length from 1 to 29, so it has at most 15 digits.
- Every digit is from 0 to 9, and every operator is `+`, `-` or `*`.
- The answer fits in a 64-bit signed integer.
