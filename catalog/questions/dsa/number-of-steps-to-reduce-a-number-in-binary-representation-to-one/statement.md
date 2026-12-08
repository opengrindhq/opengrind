You are given a positive whole number as a binary string `s`, with its most significant digit first.

Repeat the following step until the number is 1:

- If the number is even, divide it by 2.
- If the number is odd, add 1 to it.

Return how many steps it takes. The input always reaches 1.

## Constraints

- `1 <= s.length <= 500`
- `s[0]` is `1`, and every character of `s` is `0` or `1`.
