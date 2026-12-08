Compute `a` raised to the power `b`, then give the remainder after dividing by 1337. Here `a` is a positive whole number. The exponent `b` is far too large to fit in any integer type, so it is given as its list of decimal digits, most significant digit first.

Return `a^b mod 1337`.

## Constraints

- `1 <= a <= 2^31 - 1`
- `1 <= b.length <= 2000`
- `0 <= b[i] <= 9`
- `b` has no leading zeros, except that `b` may be `[0]`.
