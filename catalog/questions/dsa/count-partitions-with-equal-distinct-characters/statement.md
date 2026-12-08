Given a string `s` of lowercase English letters, cut it into one or more pieces. Each piece is a contiguous substring, and the pieces, read in order, join back into `s`.

A cut is valid when every piece has the same number of distinct characters. That shared number can be any value. A single piece always counts as valid, so the whole string is one valid cut.

Two cuts are different if they cut at different positions, even when the pieces look the same. Return how many valid cuts there are, modulo 1000000007.

## Constraints

- `1 <= s.length <= 2000`
- `s` contains only lowercase English letters
