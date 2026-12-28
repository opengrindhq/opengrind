Given an integer `n`, repeat this step until the current number is a palindrome: reverse its digits, and add the reversed number to it. The sum becomes the new current number. You start from `n`.

A palindrome reads the same forwards and backwards. Leading zeros in a reversed number disappear, so 10 reversed is 1.

<figure data-figure="question"></figure>

Return the first palindrome reached. If `n` is already a palindrome, return `n`.

The process fails, and you return `-1`, in either of these cases:

- A sum goes above 4294967295, even if that sum is a palindrome.
- 1000 additions have been made and the current number is still not a palindrome.

## Constraints

- `0 <= n <= 10^9`
