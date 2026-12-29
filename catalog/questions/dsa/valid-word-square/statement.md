Given a list of words, decide whether they form a word square.

Write the words one under another, so word `k` is row `k`, counting from 0. Column `k` is the letter at position `k` of each word, read from the top down. A word too short to have that letter is skipped.

<figure data-figure="question"></figure>

The words form a word square when row `k` and column `k` read exactly the same, for every `k`. Words can have different lengths. A row that is longer or shorter than its column is a mismatch, and so is a column with no row.

Return `true` if the words form a word square, otherwise `false`.

## Constraints

- `1 <= words.length <= 500`
- `1 <= words[i].length <= 500`
- every letter is a lowercase English letter
