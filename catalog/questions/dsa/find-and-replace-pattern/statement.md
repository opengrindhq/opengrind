A word matches a pattern when you can rename the letters of the pattern to get the word. Every letter of the pattern must become one letter, and it must become the same letter every time it appears. Two different pattern letters may never become the same letter. A letter is allowed to become itself.

Given a list of words and a pattern, return every word in the list that matches the pattern. The answer may be in any order.

## Constraints

- `1 <= words.length <= 50`
- `1 <= pattern.length <= 20`
- `words[i].length == pattern.length`
- `words` and `pattern` use only lowercase English letters.
