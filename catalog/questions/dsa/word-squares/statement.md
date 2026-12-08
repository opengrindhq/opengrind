You are given a list of `words`. Every word has the same length, and no word appears twice in the list.

A word square is a stack of words, one per row, where row `k` and column `k` read the same word, for every `k`. So a square has as many rows as each word has letters. The letter in row `r`, column `c` must match the letter in row `c`, column `r`.

Build every word square you can. Each row must be one of the given words. The same word may appear in more than one row, and a square may use it several times.

Return all the squares, in any order. Each square is a list of its rows, from top to bottom. If no square can be built, return an empty list.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 4`
- `words[i]` consists of lowercase English letters.
- All `words[i]` have the same length.
- All `words[i]` are unique.
