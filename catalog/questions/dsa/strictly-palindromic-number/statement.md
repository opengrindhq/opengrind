You are given an integer `n`. Take every base from 2 up to `n - 2`, both included, and write `n` in each one. In base 3, for example, 7 is `21`: two threes and one 1.

Return `true` if `n` is a palindrome in all of these bases, and `false` if it fails in even one. A palindrome's digits read the same from left to right as from right to left.

<figure data-figure="question"></figure>

In a base above 10, a digit can be worth 10 or more. It still counts as one digit.

## Constraints

- `4 <= n <= 10^5`
