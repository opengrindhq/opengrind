You are given a string `s` of digits. It may be a run of consecutive integers written one after another with no separators, where one integer inside the run was left out. Find the left-out integer.

A split cuts all of `s` into pieces, read from left to right. A split counts when all of these hold:

- Each piece is a decimal number with at most six digits.
- A piece starts with 0 only if it is just `0`.
- Each piece is one more or two more than the piece before it.
- Exactly one step is a step of two. The integer it passes over is the left-out integer.

<figure data-figure="question"></figure>

Return the left-out integer if exactly one split counts. If none counts, or more than one does, return -1.

## Constraints

- `1 <= s.length <= 10^4`
- Every character of `s` is a digit from `0` to `9`.
