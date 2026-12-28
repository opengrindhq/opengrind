A hidden word has `n` lowercase English letters. The suffix at position `i` is the part of the word from position `i` to the end. Positions count from 0.

The word's LCP table is an `n` by `n` grid. LCP stands for longest common prefix. Entry `[i][j]` is how many letters the suffixes at `i` and `j` share, counted from their first letters until they differ or one ends. In `aba`, the suffixes at 0 and 2 are `aba` and `a`. They share 1 letter, so entry `[0][2]` is 1.

<figure data-figure="question"></figure>

You are given a grid `lcp`. Return the word whose LCP table is exactly `lcp`. If several words fit, return the one that comes first in alphabetical order. If none does, return an empty string.

## Constraints

- `1 <= n <= 1000`, and `lcp` has `n` rows of `n` values each
- `0 <= lcp[i][j] <= n`
