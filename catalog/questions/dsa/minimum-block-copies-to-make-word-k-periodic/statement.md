You are given a word `word` and an integer `k` that divides its length. Cut the word into blocks of `k` letters: block 0 is the first `k` letters, block 1 is the next `k` letters, and so on.

<figure data-figure="question"></figure>

In one operation, you pick two blocks `i` and `j` and copy the letters of block `j` over block `i`. Block `j` does not change.

A word is **k-periodic** when all its blocks are the same.

Return the fewest operations that make `word` k-periodic. If it already is, return 0.

## Constraints

- `1 <= word.length <= 10^5`
- `1 <= k <= word.length`
- `k` divides `word.length`
- `word` has only lowercase English letters.
