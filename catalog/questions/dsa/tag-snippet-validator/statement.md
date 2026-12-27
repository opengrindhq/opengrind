You get a string `code` holding a snippet of tagged markup. Decide whether the snippet is valid.

<figure data-figure="question"></figure>

The snippet is valid when all of these hold:

- The whole snippet is one tag pair: a start tag, its content, and the matching end tag. Nothing may come before the start tag or after the end tag.
- A start tag looks like `<NAME>` and an end tag looks like `</NAME>`. A name is 1 to 9 uppercase English letters.
- An end tag closes the newest start tag that is still open, and must have the same name. Every start tag must be closed.
- Content may be empty. It may hold plain text, tag pairs and CDATA sections, in any order. Plain text is any characters other than `<`.
- A CDATA section starts with `<![CDATA[` and ends at the first `]]>` after that. Everything between them is plain text, even if it looks like a tag. If there is no such `]]>`, the snippet is invalid. A CDATA section may appear only inside a tag pair.
- Any other `<` begins a tag, which runs up to the next `>`. The text between the `<` (or the `</`) and that `>` must be a valid name. If there is no such `>`, the snippet is invalid.

Return `true` if the snippet is valid, otherwise return `false`.

## Constraints

- `1 <= code.length <= 500`
- `code` uses only letters, digits, spaces and these characters: `<`, `>`, `/`, `!`, `[`, `]`, `.`
