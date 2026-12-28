A **palindrome** reads the same forwards and backwards. A **k-mirror number** is a positive integer that is a palindrome when written in base 10, and also when written in base `k`. Numbers are written without leading zeros.

You are given two integers, `k` and `n`. Return the sum of the `n` smallest k-mirror numbers.

The picture below checks four numbers for `k = 4`. Both 5 and 55 are 4-mirror numbers. But 6 fails in base 4, and 17 fails in base 10.

<figure data-figure="question"></figure>

## Constraints

- `2 <= k <= 9`
- `1 <= n <= 30`
