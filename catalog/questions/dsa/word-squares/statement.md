You are given a list of `words`. All of them have the same length, and no word appears twice in the list.

A **word square** places one word in each row of a grid, so that row `k` and column `k` read the same word, for every `k`. It has as many rows as each word has letters.

<figure data-figure="question"></figure>

Return every word square you can build from `words`. The same word may be used in more than one row.

Each square is a list of its rows, from top to bottom. You may return the squares in any order. If no square can be built, return an empty list.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 4`
- `words[i]` consists of lowercase English letters.
- All `words[i]` have the same length.
- All `words[i]` are unique.
