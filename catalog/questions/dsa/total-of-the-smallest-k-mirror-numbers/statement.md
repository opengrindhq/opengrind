Call a whole number `x` a k-mirror when its base 10 digits form a palindrome and its base `k` digits form a palindrome too. A number is never written with leading zeros.

For example, 6 is not a 4-mirror number, because 6 is `12` in base 4 and that does not read the same both ways. The number 1 is a k-mirror number for every base `k`, since one digit always reads the same both ways.

Given the base `k` and the count `n`, add up the `n` lowest k-mirror values. Every value is counted once, and they are taken from the bottom of the ordering upward.

## Constraints

- `2 <= k <= 9`
- `1 <= n <= 30`
