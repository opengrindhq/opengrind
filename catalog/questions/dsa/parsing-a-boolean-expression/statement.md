A boolean expression has one of these forms:

- `t` is true.
- `f` is false.
- `!(e)` is the opposite of the expression `e`.
- `&(e1,e2,...,en)` is true when all of its expressions are true.
- `|(e1,e2,...,en)` is true when at least one of its expressions is true.

An `&` or `|` group holds one or more expressions. Each of `e`, `e1` and so on is itself a boolean expression, so groups can sit inside other groups.

Given a string `expression` in one of these forms, return its value: true or false. The string is always valid and has no spaces.

<figure data-figure="question"></figure>

## Constraints

- `1 <= expression.length <= 2 * 10^4`
- `expression` uses only the characters `(`, `)`, `&`, `|`, `!`, `t`, `f` and `,`
