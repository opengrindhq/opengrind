You are given a string `n` that holds a whole number. Return the palindrome nearest to that number, not counting the number itself.

A palindrome reads the same forwards and backwards. A single digit counts as a palindrome, and so does `0`.

Closeness is the absolute difference between the two numbers. If two palindromes are equally close, return the smaller one. Return the answer as a string.

## Constraints

- `1 <= n.length <= 18`
- `n` contains only the digits `0` to `9`.
- `n` has no leading zeros.
- `n` stands for a whole number from `1` to `10^18 - 1`.
