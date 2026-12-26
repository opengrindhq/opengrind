You are given a string `s` made only of the letters `'a'` and `'b'`.

In one turn, you remove one non-empty subsequence of the current string that is a palindrome. The letters left keep their order and form the string for the next turn.

Return the smallest number of turns that empties `s`.

<figure data-figure="question"></figure>

A subsequence is what remains after crossing out any number of letters, possibly none, without changing the order of the rest. A palindrome reads the same forwards and backwards.

## Constraints

- `1 <= s.length <= 1000`
- `s[i]` is either `'a'` or `'b'`
