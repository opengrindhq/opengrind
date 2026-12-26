A string `s` holds a valid mathematical expression. It is made of lowercase letters, the operators `+`, `-`, `*` and `/`, and round brackets.

<figure data-figure="question"></figure>

A pair of brackets is redundant when no operator sits directly inside it. An operator inside a deeper pair does not count for the pair around it. So a redundant pair wraps only a single letter or one other pair.

Operator precedence plays no part. A pair with an operator directly inside it is never redundant, even if removing it would not change the value.

Return true if the expression has at least one redundant pair of brackets, and false otherwise.

## Constraints

- `3 <= s.length <= 10^4`
- `s` is a valid expression made of lowercase letters, `+`, `-`, `*`, `/`, `(` and `)`.
