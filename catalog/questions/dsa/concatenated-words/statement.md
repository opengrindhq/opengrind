You get a list of words, all different. A word is built when it can be written as two or more words from the list, placed end to end.

- A word is never a piece of itself.
- The same piece may be used more than once in a word.
- A piece may be a built word too.

<figure data-figure="question"></figure>

Return every built word, in any order. If there are none, return an empty list.

## Constraints

- `1 <= words.length <= 10^4`
- `1 <= words[i].length <= 30`
- Each word uses only the lowercase letters `a` to `z`.
- All the words are different.
- `1 <= sum(words[i].length) <= 10^5`
