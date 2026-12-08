Given a string `text` that holds one JSON-like value, such as an object or a list, return the text split into indented lines.

The text has no spaces. Every opening brace `{` or bracket `[` has a matching closing `}` or `]`, and no quoted value contains a comma, brace or bracket.

Apply these rules, reading `text` from left to right:
- An opening `{` or `[` stays at the end of the current line. The next line starts one level deeper.
- A closing `}` or `]` starts its own line, one level shallower than the lines inside it.
- A comma stays at the end of the current line and ends it. The next line stays at the same level.
- Any other character is copied, in order, onto the current line.
- One level of indent is four spaces. Never return an empty line.

Return the lines in order.

## Constraints

- `1 <= text.length <= 2000`
- `text` has no spaces. It holds letters (including non-ASCII letters), digits, quotes, colons, commas, braces and brackets.
