A word of `n` lowercase English letters has an LCP table: an `n` by `n` grid. Entry `[i][j]` counts how many leading letters the suffix starting at position `i` shares with the suffix starting at position `j`. Positions are 0-indexed.

Given `lcp`, return the word that comes first in alphabetical order among all words whose LCP table is exactly `lcp`. If no word has that table, return an empty string.

## Constraints

- `1 <= n <= 1000`, and `lcp` has `n` rows of `n` values each
- `0 <= lcp[i][j] <= n`
