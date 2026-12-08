Implement the idea behind C's strtok. Given a string and a set of delimiter characters, return the tokens that repeated calls to strtok would produce, in order.

Every character in `delimiters` is a separator. A token is a maximal run of characters that are not delimiters. Each delimiter character counts on its own, so `,;` means comma or semicolon, not the two characters side by side. Several delimiters in a row act as one separator, and delimiters at the start or end of the text produce nothing. Tokens are never empty.

Return every token in the order it appears. If there are none, return an empty list. Comparison is case-sensitive, and any character that is not a delimiter, spaces included, belongs to a token.

## Constraints

- `0 <= text.length <= 10^5`
- `0 <= delimiters.length <= 100`
