Convert an infix expression to postfix notation, also called reverse Polish notation. In infix, each operator sits between its two operands. In postfix, each operator comes after its operands, and no brackets are needed.

Given `expression`, return its postfix form as one string, with no spaces or separators between characters.

The expression can contain:

- Operands: one lowercase letter (`a` to `z`) or one digit (`0` to `9`).
- Binary operators: `+`, `-`, `*`, `/`, `^`.
- Round brackets, to group part of the expression.

Precedence, from highest to lowest:

- `^`
- `*` and `/`
- `+` and `-`

Associativity: `^` groups from the right, so `a^b^c` means `a^(b^c)`. Every other operator groups from the left, so `a-b-c` means `(a-b)-c`. Brackets override both rules.

The expression is always valid and properly bracketed. Every operator is binary, and the input has no whitespace.

## Constraints

- `1 <= expression.length <= 10`
- The expression is valid and properly bracketed.
- Every operand is a single character.
- Every operator is binary.
