Given a string `s` of lowercase English letters, cut it into one or more contiguous pieces. Read in order, the pieces join back into `s`.

<figure data-figure="question"></figure>

A cut is valid when every piece has the same number of distinct characters. That shared number can be any value. The whole string as one piece is always valid.

Two cuts are different if they cut at different positions, even when the pieces look the same. Return the number of valid cuts, modulo 1000000007.

## Constraints

- `1 <= s.length <= 2000`
- `s` contains only lowercase English letters
