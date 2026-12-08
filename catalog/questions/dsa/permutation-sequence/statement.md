Take the digits 1 to n, each used once. Every way of writing them in a row is an arrangement, and there are n! of them. Sort the arrangements from smallest to largest, comparing digit by digit from the left. Each arrangement is then a position in that sorted list, counting from 1.

Given n and a position k, return the arrangement at position k as a string of digits.

## Constraints

- `1 <= n <= 9`
- `1 <= k <= n!`
