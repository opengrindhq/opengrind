You get a list `words` and two words, `word1` and `word2`. Both appear in the list, and each may appear more than once.

The distance between two places in the list is the difference between their indices. Return the smallest distance between a place that holds `word1` and a place that holds `word2`. Either one may come first.

`word1` and `word2` may be the same word. Then return the smallest distance between two different places that hold that word.

<figure data-figure="question"></figure>

## Constraints

- `2 <= words.length <= 10^5`
- `1 <= words[i].length <= 10`
- Each word uses only the lowercase letters `a` to `z`.
- `word1` and `word2` both appear in `words`.
- If `word1` equals `word2`, that word appears at least twice in `words`.
