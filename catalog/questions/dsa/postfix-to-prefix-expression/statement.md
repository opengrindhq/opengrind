Given a valid postfix expression, write the same expression in prefix form.

In postfix, each operator comes after its two operands, as in `ab+`. In prefix, each operator comes before its two operands, as in `+ab`. An operand is a letter or a whole smaller expression.

<figure data-figure="question"></figure>

Each lowercase letter is an operand on its own, and letters may repeat. The operators are `+`, `-`, `*` and `/`. Operand order matters: in `ab-` the first letter is the left operand, so the answer is `-ab`, not `-ba`.

If the expression is a single letter, the answer is that letter.

Return the prefix expression as a string.

## Constraints

- `1 <= expr.length <= 100000`
- `expr` is a valid postfix expression: every operator has two operands before it, and the whole string reduces to one expression.
- `expr` contains only lowercase letters and the operators `+`, `-`, `*` and `/`.
