You are given a list of words, `words`, and two words, `word1` and `word2`, that both appear in that list. Return the smallest distance between a place where `word1` appears and a place where `word2` appears. The distance is the difference between their indices.

The two words may be the same word. In that case, find the smallest distance between two different places where that word appears.

## Constraints

- `1 <= words.length <= 10^5`
- Each word is between 1 and 10 lowercase English letters long.
- `word1` and `word2` are in `words`.
- If `word1` equals `word2`, that word appears at least twice in `words`.
