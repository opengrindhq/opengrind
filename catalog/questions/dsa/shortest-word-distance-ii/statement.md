You get a list `words`. The same word may appear in it more than once.

The gap between two words is how many positions apart they are, so neighbours have a gap of 1.

Build a class `WordDistance`:

- `WordDistance(words)` takes the list. It never changes after that.
- `shortest(word1, word2)` returns the smallest gap between any `word1` and any `word2` in the list. Either word may come first.

`shortest` is called many times on the same object, often with different words.

The picture shows the list and the question of the third example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= words.length <= 3 * 10^4`
- Each word has 1 to 10 lowercase English letters.
- `word1` and `word2` both appear in `words`, and `word1 != word2`.
- `shortest` is called at most `5000` times.
