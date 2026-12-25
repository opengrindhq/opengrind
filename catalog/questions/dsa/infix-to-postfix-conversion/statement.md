You are given a string `expression`, written the usual way, with each operator between its two operands. This is called infix. Rewrite it as postfix, where each operator comes after both of its operands, and return the result as one string.

The operands keep their order. Postfix needs no brackets, so leave them out. Put no spaces or separators in the answer.

The expression is made of:

- Operands: one lowercase letter (`a` to `z`) or one digit (`0` to `9`).
- Operators: `+`, `-`, `*`, `/` and `^` (power). Each one stands between two operands or brackets, never as a sign in front of one.
- Round brackets. They may be nested, and they may be there without need, as in `((a))`.

Brackets are worked out first. After that, these rules decide which operator goes first:

- `^` binds tightest, then `*` and `/`, then `+` and `-`.
- `^` groups from the right, so `a^b^c` means `a^(b^c)`.
- The others group from the left when they bind equally tightly, such as `+` and `-`. So `a-b+c` means `(a-b)+c`.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= expression.length <= 10`
- `expression` is valid, its brackets are balanced, and it has no spaces.
