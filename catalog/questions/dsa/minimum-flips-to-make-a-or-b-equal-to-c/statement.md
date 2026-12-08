Three positive integers `a`, `b` and `c` are given. A flip changes one binary digit of `a` or of `b`: a `0` becomes a `1`, or a `1` becomes a `0`. Digits above a number's highest `1` are `0`s, and they can be flipped too.

Bitwise OR combines two numbers so that each binary digit of the result is `1` when either input has a `1` in that position.

Return the fewest flips needed so that the bitwise OR of the final `a` and the final `b` equals `c`.

## Constraints

- `1 <= a <= 10^9`
- `1 <= b <= 10^9`
- `1 <= c <= 10^9`
