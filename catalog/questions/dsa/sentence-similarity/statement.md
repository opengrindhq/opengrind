You are given two sentences as arrays of words, `sentence1` and `sentence2`. You are also given `similar_pairs`, a list of pairs of words that count as similar.

Two sentences are similar when both of these hold:

- They have the same number of words.
- At each position, the two words are identical or form a listed pair. The pair `[x, y]` counts in either order.

Similarity does not chain. If `[a, b]` and `[b, c]` are listed, `a` and `c` are not similar unless they are listed as a pair too.

Upper and lower case letters are different, so `Cat` and `cat` are different words.

Return `true` if the sentences are similar, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(sentence1), len(sentence2) <= 1000`
- Each word in the sentences has between 1 and 20 English letters.
- `0 <= len(similar_pairs) <= 1000`
- Each pair has exactly two words, each with between 1 and 20 English letters.
- All pairs are distinct.
