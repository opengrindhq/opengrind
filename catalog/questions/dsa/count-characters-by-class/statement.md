A text is read from left to right, one character at a time. The reading ends at the first `$`. That dollar sign and everything after it are ignored. If the text has no `$`, the whole text is read.

Among the characters read, count three groups:

- lowercase letters, `a` to `z`
- digits, `0` to `9`
- whitespace: a space, a tab (`\t`) or a newline (`\n`)

Return the three counts as a list in that order: `[letters, digits, whitespace]`. Any other character is not counted. That includes capital letters, symbols, and other whitespace such as a carriage return.

<figure data-figure="question"></figure>

## Constraints

- `0 <= length of text <= 10^5`
