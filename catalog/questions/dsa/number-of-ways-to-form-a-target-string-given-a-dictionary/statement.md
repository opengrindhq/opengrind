You are given a list of words that all have the same length, and a target string.

Write the words one under another, so that each position in the words forms a column. Spell the target one letter at a time, from first to last. Take each letter from any word, at a column where that word holds that letter.

Each letter must come from a column further right than the letter before it. The same word can supply several letters.

Two ways are different if, for at least one letter of the target, they take it from a different word or a different column. Return the number of ways to spell the target, modulo 10^9 + 7. If there is no way, return 0.

The picture shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 1000`
- All words have the same length. The same word can appear more than once, and each copy counts as a different word.
- `1 <= target.length <= 1000`. The target can be longer than the words.
- Words and target contain only lowercase English letters.
