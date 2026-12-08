A boolean expression has one of these forms:

- `t` is true.
- `f` is false.
- `!(e)` is the opposite of the expression `e`.
- `&(e1,e2,...,en)` is true only when every one of its `n` expressions is true, where `n` is at least 1.
- `|(e1,e2,...,en)` is true when at least one of its `n` expressions is true, where `n` is at least 1.

Each of `e`, `e1`, and so on is itself a boolean expression, so groups can sit inside other groups.

Given a string `expression` in this form, return the value it evaluates to. The string is always valid.

## Constraints

- `1 <= expression.length <= 2 * 10^4`
- `expression` uses only the characters `(`, `)`, `&`, `|`, `!`, `t`, `f` and `,`
