You get a list of distinct lowercase words. A word counts as built when it can be written as two or more words from the list placed end to end. Each piece must be another word from the list, and a word is never its own piece. The same piece may be used more than once.

Return every built word. The order of the answer does not matter.

## Constraints

- `1 <= words.length <= 10^4`
- `1 <= words[i].length <= 30`
- Each word uses only the lowercase letters `a` to `z`.
- All the words are distinct.
- `1 <= sum(words[i].length) <= 10^5`
