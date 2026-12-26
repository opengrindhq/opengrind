You are given a prefix expression as a string. In a prefix expression each operator comes before its two operands. The operands are lowercase letters, and the operators are `+`, `-`, `*` and `/`. The expression is always valid.

Return the equivalent infix expression. Put each operator between its two operands, and wrap every operation in its own pair of parentheses, including the outermost one. A lone letter gets no parentheses. Write no spaces.

<figure data-figure="question"></figure>

## Constraints

- `1 <= expression.length <= 10^5`
- `expression` contains only lowercase letters and the operators `+`, `-`, `*` and `/`.
- `expression` is a valid prefix expression: every operator has exactly two operands.
