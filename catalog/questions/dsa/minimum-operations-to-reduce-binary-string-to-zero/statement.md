You are given a string `s` of binary digits, with the most significant digit first. Read it as a whole number. It may start with zeros, which don't change its value.

Bring the number down to 0, one step at a time:

- If the number is odd, subtract 1 from it.
- If the number is even, divide it by 2.

Return how many steps it takes. If the number is already 0, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 500`
- Each character of `s` is `0` or `1`.
