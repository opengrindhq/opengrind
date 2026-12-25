You are given a positive integer `a` and an exponent `b`. The exponent can be too large for any integer type, so it comes as a list of its decimal digits, most significant digit first. For example, `b = [2, 6]` means the exponent 26.

Return the remainder when `a` raised to the power `b` is divided by 1337.

Any `a` raised to the power 0 is 1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a <= 2^31 - 1`
- `1 <= b.length <= 2000`
- `0 <= b[i] <= 9`
- `b` has no leading zeros, except that `b` may be `[0]`.
