You are given a string `exp`, a boolean expression. Its operands are `T` (true) and `F` (false). Between each two neighbouring operands is one operator: `&` (AND), `|` (OR) or `^` (XOR, true when exactly one side is true).

Parentheses decide the order in which the operators are evaluated. No operator has priority over another. A grouping adds enough parentheses that every operator has exactly one left side and one right side. An operand on its own has one grouping.

Count the groupings that make the whole expression true. Return the count modulo 1000000007.

<figure data-figure="question"></figure>

## Constraints

- `1 <= exp.length <= 199`
- `exp.length` is odd
- `exp` contains only `T`, `F`, `&`, `|` and `^`, with operands and operators alternating, starting and ending with an operand
