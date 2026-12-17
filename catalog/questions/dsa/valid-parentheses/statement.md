You get a string `s` of round, square and curly brackets. Return `true` if the brackets are balanced, and `false` if not.

They are balanced when all three rules hold:

- Every opening bracket is closed by a later closing bracket of the same kind.
- Every closing bracket closes exactly one opening bracket, and no two close the same one.
- A bracket closes only after every bracket opened inside it has closed.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only the characters `(`, `)`, `[`, `]`, `{` and `}`.
