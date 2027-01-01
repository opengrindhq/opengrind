Count the strings of length `n` that use only the letters `R`, `B` and `G`, and hold enough of each. You are given `n` and the three minimums `r`, `b` and `g`. A string counts when all of these hold:

- It has at least `r` letters `R`.
- It has at least `b` letters `B`.
- It has at least `g` letters `G`.

The letters can be in any order. The picture shows two strings of four letters that count when each minimum is 1, and two that don't.

<figure data-figure="question"></figure>

Return the number of strings that count. It can be larger than a 32-bit integer holds, but always fits in a signed 64-bit one.

## Constraints

- `1 <= n <= 20`
- `1 <= r`
- `1 <= b`
- `1 <= g`
- `r + b + g <= n`
