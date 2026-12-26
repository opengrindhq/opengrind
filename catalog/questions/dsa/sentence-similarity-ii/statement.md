A sentence is given as a list of words. You get two sentences, `sentence1` and `sentence2`, and a list `similar_pairs`. Each pair `[x, y]` says that the words `x` and `y` are similar.

Some words are similar without a pair naming them both:

- A word is always similar to itself.
- Similarity works both ways: if `x` is similar to `y`, then `y` is similar to `x`.
- Similarity carries on through a chain: if `a` is similar to `b`, and `b` is similar to `c`, then `a` is similar to `c`.

Two sentences are similar when they have the same number of words, and the two words at every position are similar.

<figure data-figure="question"></figure>

Return `true` if the two sentences are similar, and `false` otherwise. Upper and lower case letters make different words: `Tea` and `tea` are not the same word.

## Constraints

- `1 <= sentence1.length, sentence2.length <= 1000`
- Every word has between 1 and 20 letters, and uses only English letters
- `0 <= similar_pairs.length <= 2000`
- Every pair in `similar_pairs` has exactly two words
