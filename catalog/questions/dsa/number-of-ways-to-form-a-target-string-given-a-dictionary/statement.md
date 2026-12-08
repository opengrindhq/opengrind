You are given a list of words that all have the same length, and a target string.

Line the words up one under another, so that each position in the words forms a column. Build the target one letter at a time, from its first letter to its last. Each letter of the target is taken from some word, at a column where that word holds the same letter.

The columns must strictly increase: after a letter is taken from column c, every later letter must come from a column greater than c.

Two ways are different if, at some step, they take the letter from a different word or from a different column. Count the ways to build the target, and return the count modulo 10^9 + 7.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 1000`
- All words have the same length.
- `1 <= target.length <= 1000`
- Words and target contain only lowercase English letters.
