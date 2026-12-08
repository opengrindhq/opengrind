A string holds a valid mathematical expression. It uses lowercase letters as operands, the operators +, -, * and /, and round brackets.

A pair of brackets is redundant when no operator sits directly inside it, outside any deeper pair of brackets. Such a pair wraps a single letter or another bracketed group, so removing it would change nothing.

Operator precedence plays no part: a pair with an operator directly inside it is never redundant.

Return true if the expression contains at least one redundant pair of brackets, and false otherwise.

## Constraints

- `3 <= s.length <= 10^4`
- `s` is a valid expression made of lowercase letters, `+`, `-`, `*`, `/`, `(` and `)`.
