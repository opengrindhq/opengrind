You get three positive integers `a`, `b` and `c`. A flip changes one binary digit of `a` or of `b`: a `0` becomes a `1`, or a `1` becomes a `0`. The zeros in front of a number's highest `1` can be flipped too. You can't change `c`.

Bitwise OR, written `a OR b`, compares two numbers digit by digit in binary. The result has a `1` in each place where at least one of them has a `1`, and a `0` everywhere else.

Return the fewest flips that make `a OR b` equal to `c`. If it is equal already, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a <= 10^9`
- `1 <= b <= 10^9`
- `1 <= c <= 10^9`
