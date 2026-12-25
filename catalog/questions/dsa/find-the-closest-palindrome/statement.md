You are given a string `n` that holds a whole number. Return the palindrome nearest to that number, not counting the number itself.

A palindrome reads the same forwards and backwards. Every single digit is a palindrome, and that includes `0`.

The distance between two numbers is their absolute difference. If two palindromes are equally near, return the smaller one. Return the answer as a string.

In the picture below, `n` is `99`. It is a palindrome itself, so it can't be the answer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n.length <= 18`
- `n` contains only the digits `0` to `9`, with no leading zeros.
- `n` stands for a whole number from `1` to `10^18 - 1`. The answer can have one digit more than `n`.
