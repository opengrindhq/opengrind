You are given `s`, a string of `n` bits. Return its two's complement, as a string of the same length.

To get the two's complement:

1. Flip every bit: each `0` becomes `1`, and each `1` becomes `0`.
2. Add one to the result, as a binary number.

The answer keeps exactly `n` bits, leading zeros included. If adding one needs an extra bit at the front, drop that bit.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 20`, where `n` is the length of `s`
- `s` contains only the characters `0` and `1`
