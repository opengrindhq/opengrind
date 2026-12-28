You are given four integers `a`, `b`, `c` and `d`. Make every pair of a number `i` from `a` to `b` and a number `j` from `c` to `d`. Both ends of each range are included.

For each pair, work out `i ^ j`, the bitwise XOR of the two numbers. It has a 1 in each binary place where `i` and `j` differ.

<figure data-figure="question"></figure>

Return the sum of all these values, modulo `1000000007`.

## Constraints

- `1 <= a <= b <= 5000`
- `1 <= c <= d <= 5000`
