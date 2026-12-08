You are provided a string `s` made entirely of characters `'a'` and `'b'`.

Each turn lets you pick one non-empty subsequence of the current string that is a palindrome and remove it; the remaining characters keep their order and form the string for the next turn.

Compute the minimum number of turns needed to reduce `s` to an empty string.

A subsequence is derived by omitting characters without modifying the order of what remains. A palindrome reads the same backwards and forwards.

## Constraints

- `1 <= s.length <= 1000`
- `s[i]` is either `'a'` or `'b'`
