Two binary strings `s1` and `s2` have the same length `n`, and `x` is a positive whole number. Positions are numbered from 0. Flipping a character changes a 0 into a 1, or a 1 into a 0.

You may apply these operations to `s1` as many times as you like:

- Choose two different positions `i` and `j` and flip both of them. This costs `x`.
- Choose a position `i` with `i < n - 1` and flip `s1[i]` and `s1[i + 1]`. This costs 1.

Return the least total cost that makes `s1` equal to `s2`, or -1 if that cannot be done.

## Constraints

- `1 <= n, x <= 500`
- `s1` and `s2` have length `n` and contain only the characters `0` and `1`.
