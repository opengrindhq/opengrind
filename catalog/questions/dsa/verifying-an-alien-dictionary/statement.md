Words are written in an alien language. It uses the usual English letters, but in a different order, given as `order`: a permutation of all 26 lowercase letters.

Compare two words the usual way, using that letter order. Find the first place where they differ. The word with the earlier letter there comes first. If one word is a prefix of the other, the shorter word comes first.

Given a list of words in the order they are written, return `true` if they are sorted in this language, and `false` otherwise. Equal words count as sorted.

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 20`
- `order.length == 26`
- All characters in `words[i]` and `order` are lowercase English letters, and `order` uses each letter once.
