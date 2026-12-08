Each word is made only of lowercase letters. Call word `A` a *parent* of word `B` when `B` is exactly `A` with one extra letter inserted somewhere, and the other letters keep their order.

A *chain* is a list of words in which each word is a parent of the word after it. A single word is a chain of length one. Each entry in the input can be used at most once.

Return the length of the longest chain that can be built from the given words.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 16`
- `words[i]` contains only lowercase English letters.
