Rearrange the letters of `s` into a new string of the same length. The new string is an anti-palindrome when no mirrored pair of positions holds the same letter: for every index `i`, the letter at `i` differs from the letter at `n - 1 - i`, where `n` is the length.

Return the lexicographically smallest anti-palindrome that is a rearrangement of the letters of `s`. If no rearrangement works, return the string "-1".

## Constraints

- `2 <= s.length <= 100000`
- `s.length` is even
- `s` contains only lowercase English letters
