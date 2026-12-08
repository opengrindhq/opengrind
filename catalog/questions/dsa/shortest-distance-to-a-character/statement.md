Suppose you have a word `s` and one letter `c` that appears somewhere in it, at least once.

For every position in the word, measure how many steps separate that position from the closest spot where `c` sits. Positions count from 0. Steps are plain differences of positions, so going from position 2 to position 5 is 3 steps.

Output these step counts as a list with one entry per position, in the same order as the word.

## Constraints

- `1 <= s.length <= 10^4`
- `s` consists only of lowercase English letters.
- `c` is a lowercase English letter.
- `c` occurs at least once in `s`.
