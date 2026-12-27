A **palindrome** reads the same forwards and backwards. For example, 7, 22 and 121 are palindromes.

Call a positive integer **special** when both of these hold:

- It is a palindrome.
- Its square root is a whole number, and that root is a palindrome too.

You are given two positive integers, `left` and `right`, as strings. Return how many special numbers there are from `left` to `right`, counting both ends.

The picture below checks five numbers from the range 100 to 700.

<figure data-figure="question"></figure>

## Constraints

- `1 <= left.length, right.length <= 18`
- `left` and `right` contain only digits, with no leading zeros.
- `1 <= left <= right <= 10^18 - 1`
