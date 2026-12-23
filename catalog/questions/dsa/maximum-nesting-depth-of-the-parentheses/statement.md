You get a string `s` made of digits, the operators `+`, `-`, `*` and `/`, and round parentheses. The parentheses are valid: each opening one is closed by its own closing one later in `s`.

Read `s` from left to right. The depth at any point is the number of pairs that have opened and not yet closed.

<figure data-figure="question"></figure>

Return the largest depth reached anywhere in `s`. If `s` has no parentheses, return 0.

The rest of `s` need not be real arithmetic: `()` and `(1)(2)` are both allowed.

## Constraints

- 1 <= s.length <= 100
- `s` contains only the digits 0 to 9 and the characters `+`, `-`, `*`, `/`, `(` and `)`.
- The parentheses in `s` are valid.
