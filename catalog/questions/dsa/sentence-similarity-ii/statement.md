A sentence is a list of words. You get two sentences, `sentence1` and `sentence2`, and a list `similar_pairs` where each pair `[x, y]` says that the words `x` and `y` are similar.

Two sentences are similar when they have the same number of words, and the two words at every position are similar.

A word is always similar to itself. Similarity carries on through chains: if `a` is similar to `b`, and `b` is similar to `c`, then `a` is similar to `c`, even when no pair names `a` and `c` together. Words are compared exactly, so upper and lower case letters make different words.

Return `true` if the two sentences are similar, and `false` otherwise.

## Constraints

- `1 <= sentence1.length, sentence2.length <= 1000`
- Every word has between 1 and 20 letters, and uses only English letters
- `0 <= similar_pairs.length <= 2000`
- Every pair in `similar_pairs` has exactly two words
