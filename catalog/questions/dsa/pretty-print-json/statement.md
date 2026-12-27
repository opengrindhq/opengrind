`text` holds one JSON-like value, such as an object or a list, written on a single line. Split it into indented lines and return them in order.

Read `text` from left to right:

- An opening `{` or `[` is added to the current line and ends it. What follows it is one level deeper.
- A closing `}` or `]` starts a new line, one level shallower than what it closes. So it lines up with the line that opened it.
- A comma ends the current line and stays on it, even right after a closing `}` or `]`. The level doesn't change.
- Any other character is added to the current line.

Each level is indented by four spaces. Never return an empty line: `{}` gives just two lines, `{` and `}`.

<figure data-figure="question"></figure>

Every opening brace or bracket has its matching closing one. Every comma, brace and bracket is part of the structure, never part of a quoted value.

## Constraints

- `1 <= text.length <= 2000`
- `text` has no spaces. It holds letters (including non-ASCII letters), digits, quotes, colons, commas, braces and brackets.
