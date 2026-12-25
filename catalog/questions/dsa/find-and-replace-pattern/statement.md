You have a list of words and a pattern. A word matches the pattern when you can rename the pattern's letters and get the word.

- Each pattern letter becomes one letter, and it becomes that same letter everywhere it appears.
- Two different pattern letters can't become the same letter.
- A letter may become itself.

Return every word that matches, in any order. If no word matches, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 50`
- `1 <= pattern.length <= 20`
- `words[i].length == pattern.length`
- `words` and `pattern` use only lowercase English letters.
