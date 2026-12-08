You get a string `code` holding a snippet of tagged markup. Decide whether the snippet is valid.

The snippet is valid when all of these hold:

- The whole snippet is one tag pair: a start tag, its content, and the matching end tag. Nothing may come before the start tag or after the end tag.
- A start tag looks like `<NAME>` and an end tag looks like `</NAME>`. A name is 1 to 9 uppercase English letters. An end tag must close the most recent start tag that is still open, and its name must be the same.
- Content may hold plain text, tag pairs and CDATA sections. Plain text is any characters other than `<`.
- A CDATA section starts with `<![CDATA[` and ends at the first `]]>` after that. Everything inside it is plain text, even if it looks like a tag. A CDATA section may appear only inside a tag pair.
- Any other `<` begins a tag. The tag runs up to the next `>`. The text between the `<` (or the `</`) and that `>` is the name, so it must be a valid name. If there is no `>` after the `<`, the snippet is invalid.

Return `true` if the snippet is valid, otherwise return `false`.

## Constraints

- `1 <= code.length <= 500`
- `code` uses only letters, digits, spaces and these characters: `<`, `>`, `/`, `!`, `[`, `]`, `.`
