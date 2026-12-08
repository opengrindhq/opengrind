Given a valid postfix expression, write the same expression in prefix form.

In postfix, each operator comes after its two operands, as in `ab+`. In prefix, each operator comes before its two operands, as in `+ab`. The two forms mean the same thing.

Each lowercase letter is one operand. The operators are `+`, `-`, `*` and `/`. Operand order matters: in `ab-` the first letter is the left operand, so the answer is `-ab`, not `-ba`.

Return the prefix expression as a string.

## Constraints

- `1 <= expr.length <= 100000`
- `expr` is a valid postfix expression: every operator has two operands before it, and the whole string reduces to one expression.
- `expr` contains only lowercase letters and the operators `+`, `-`, `*` and `/`.
