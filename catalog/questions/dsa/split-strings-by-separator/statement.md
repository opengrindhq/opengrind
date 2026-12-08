You get a list of words, `words`, and one separator character, `separator`. Cut every word at each place where the separator appears. The separator itself is dropped from the pieces.

Go through the words from first to last, and each word from left to right. Collect every piece you find, in that order, but leave out any piece that is empty. Return the collected pieces.

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 20`
- Each character of `words[i]` is a lowercase English letter or one of the characters `.`, `,`, `|`, `#`, `@` and `$`.
- `separator` is one of the characters `.`, `,`, `|`, `#`, `@` and `$`.
