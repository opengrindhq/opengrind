You are given a list of synonym pairs and a sentence, both as lists of words. The pairs come flat: `pairs[0]` and `pairs[1]` are synonyms of each other, then `pairs[2]` and `pairs[3]`, and so on.

Make a new sentence by going through the words of `sentence`. Keep each word as it is, or replace it with one of its synonyms. Each position is chosen on its own, so keeping every word is allowed.

Synonyms are direct only. If `a` is paired with `b`, and `b` with `c`, then `a` can't become `c` unless they are a pair too. A word may be in several pairs, and the same pair may be listed more than once.

<figure data-figure="question"></figure>

Return every different sentence you can make, once each, in alphabetical order, where a space comes before every letter. Join the words of a sentence with single spaces.

## Constraints

- `pairs` has an even length 2N, with `1 <= N <= 8`
- `sentence` has between 1 and 8 words
- Every word uses only lowercase English letters and has length from 1 to 10
