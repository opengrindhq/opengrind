You are given an integer `n`. Do these steps in order.

1. Reverse the digits of `n`. Any leading zeros in the reversed number are dropped.
2. Square the reversed number.
3. Read the squared number from left to right and keep its even digits: 0, 2, 4, 6 and 8.

Return the kept digits in the order they appear, separated by single spaces. If the squared number has no even digits, return an empty string.

## Constraints

- `0 <= n <= 10^6`
