Two sentences are given as arrays of words, `sentence1` and `sentence2`. `similar_pairs` lists pairs of words that count as similar. Each pair is `[x, y]`. Words are compared exactly, so `Cat` and `cat` are different words.

Two sentences are similar when they have the same number of words and, at each position, the two words are either identical or form a similar pair. A pair works in either order.

Similarity does not chain. If `a` is similar to `b`, and `b` is similar to `c`, that does not make `a` similar to `c`.

Return `true` if the sentences are similar, and `false` otherwise.

## Constraints

- `1 <= len(sentence1), len(sentence2) <= 1000`
- Each word in the sentences has between 1 and 20 English letters.
- `0 <= len(similar_pairs) <= 1000`
- Each pair has exactly two words, each with between 1 and 20 English letters.
- All pairs are distinct.
