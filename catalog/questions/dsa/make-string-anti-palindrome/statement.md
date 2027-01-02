You are given a string `s` of even length `n`. Rearrange all its letters into a new string of the same length.

Position `i` and position `n - 1 - i` are a mirrored pair: the first with the last, the second with the second to last, and so on. The new string is an **anti-palindrome** when every mirrored pair holds two different letters.

<figure data-figure="question"></figure>

Return the anti-palindrome that comes first in alphabetical order (the lexicographically smallest one). If `s` already is that string, return it unchanged. If no rearrangement works, return the string `"-1"`.

## Constraints

- `2 <= s.length <= 100000`
- `s.length` is even
- `s` contains only lowercase English letters
