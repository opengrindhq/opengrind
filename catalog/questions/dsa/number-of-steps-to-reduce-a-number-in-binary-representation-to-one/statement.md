You are given a positive integer as a binary string `s`, with its most significant digit first.

Repeat this step until the number is 1:

- If the number is even, divide it by 2.
- If the number is odd, add 1 to it.

Return how many steps it takes. The number always reaches 1. If it is 1 at the start, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 500`
- `s[0]` is `1`, and every character of `s` is `0` or `1`.
