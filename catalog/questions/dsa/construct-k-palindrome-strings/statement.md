You are given a string `s` and an integer `k`. Decide whether all the letters of `s` can be split into exactly `k` palindromes. A palindrome reads the same forwards and backwards.

- Every letter of `s` is used exactly once, with none left over.
- Each palindrome has at least one letter. A single letter is a palindrome.
- You may put the letters in any order. They don't have to stay in the order of `s`.

<figure data-figure="question"></figure>

Return `true` if it can be done, otherwise `false`. Note that `k` can be larger than the number of letters.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists of lowercase English letters.
- `1 <= k <= 10^5`
