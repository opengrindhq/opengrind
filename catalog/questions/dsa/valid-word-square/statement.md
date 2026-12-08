Given a list of words, decide whether they form a word square.

Word `k` is row `k`. Column `k` is read from the top down: the letter at position `k` of word 0, then of word 1, and so on, skipping any word that has no letter at position `k`.

The words form a word square when, for every position `k` that some word has a letter at, row `k` exists and reads exactly the same as column `k`. Words can have different lengths, so a column that is longer or shorter than its row is a mismatch.

Return `true` if the words form a word square, otherwise `false`.

## Constraints

- `1 <= words.length <= 500`
- `1 <= words[i].length <= 500`
- every letter is a lowercase English letter
