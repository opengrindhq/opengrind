You get a string `s` made only of the characters `(` and `)`. Return the length of its longest balanced piece.

A piece is a run of neighbouring characters. It is balanced when every bracket in it has a partner in the same piece: each `(` is closed by a later `)`, and pairs may sit side by side or inside each other. So `()`, `(())` and `()()` are balanced, but `)(` and `((` are not.

<figure data-figure="question"></figure>

If no piece is balanced, return 0. The string may be empty.

## Constraints

- `0 <= len(s) <= 3 * 10^4`
- Each character of `s` is `(` or `)`
