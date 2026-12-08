Design a `WordDistance` object. It is created from a list of words, and then it answers many questions about how close two of those words sit in the list.

- `WordDistance(words)` stores the list of words.
- `shortest(word1, word2)` returns the smallest gap between a place where `word1` appears and a place where `word2` appears. The gap is the difference between their indices, so two neighbouring words are 1 apart.

Every question names two different words, and both are in the list.

## Constraints

- `1 <= words.length <= 3 * 10^4`
- Each word is between 1 and 10 lowercase English letters long.
- `word1` and `word2` are in `words`, and `word1 != word2`.
- At most `5000` calls are made to `shortest`.
