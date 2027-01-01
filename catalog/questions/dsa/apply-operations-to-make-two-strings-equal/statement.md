You are given two strings `s1` and `s2` of the same length `n`, made only of the characters `0` and `1`, and a positive integer `x`. Positions are numbered from 0. Flipping a character changes a `0` into a `1`, or a `1` into a `0`.

You may apply these operations to `s1`, in any order and as many times as you like:

- Choose any two different positions and flip both. This costs `x`.
- Choose two neighbouring positions, `i` and `i + 1`, and flip both. This costs 1.

Return the least total cost that makes `s1` equal to `s2`. Return 0 if they are already equal, and -1 if it cannot be done.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, x <= 500`
- `s1` and `s2` have length `n` and contain only the characters `0` and `1`.
