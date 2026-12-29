Split `text` into tokens, the way repeated calls to C's `strtok` do.

Each character in `delimiters` is a separator on its own. So `,;` means a comma or a semicolon, not the two side by side.

A token is a stretch of characters between delimiters, or between a delimiter and an end of the text. It holds no delimiter and is never empty. So several delimiters in a row act as one, and delimiters at the start or the end of the text add nothing.

Return all the tokens in the order they appear. The same token may appear more than once. If there are none, return an empty list.

The picture shows the fourth example.

<figure data-figure="question"></figure>

- Any character that isn't in `delimiters`, a space included, is part of a token.
- Upper and lower case are different characters.
- If `delimiters` is empty, nothing splits the text. A text that isn't empty is then one token.

## Constraints

- `0 <= text.length <= 10^5`
- `0 <= delimiters.length <= 100`
