Given a non-negative integer n, repeat the following step until the current number is a palindrome.

Step: reverse the digits of the current number and add the reversed number to it. Leading zeros in the reversal disappear, so the reversal of 10 is 1. The sum becomes the new current number.

Return the first palindrome reached. A palindrome reads the same forwards and backwards. If n is already a palindrome, return n.

The process fails, and you return -1, when either of these happens:
- 1000 additions have been made and the current number is still not a palindrome.
- A sum goes above 4294967295.

## Constraints
- `0 <= n <= 10^9`
- Return `-1` when no palindrome is reached under the rules above.
