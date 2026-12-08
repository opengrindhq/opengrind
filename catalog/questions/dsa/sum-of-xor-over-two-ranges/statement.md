Given four integers `a`, `b`, `c` and `d`, look at every pair made from a number `i` with `a <= i <= b` and a number `j` with `c <= j <= d`. For each pair, take the bitwise XOR of `i` and `j`, using the `^` operator found in most languages.

Return the sum of all these XOR values, modulo 1000000007.

## Constraints

- `1 <= a <= b <= 5000`
- `1 <= c <= d <= 5000`
