A string of lowercase letters is changed by one fixed move, again and again, until it is in sorted (alphabetical, non-decreasing) order. Count how many moves that takes.

One move on `s` works like this:

1. Find the last position `i`, with `i` at least 1, whose character is smaller than the character just before it.
2. Find the last position `j`, at or after `i`, such that every character from `i` through `j` is smaller than the character at `i - 1`.
3. Swap the characters at `i - 1` and `j`.
4. Reverse everything from position `i` to the end.

Return the number of moves needed to sort `s`. The count can be large, so return it modulo 10^9 + 7.

## Constraints

- `1 <= len(s) <= 3000`
- `s` contains only lowercase English letters
