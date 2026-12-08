A boolean expression is a string of operands and operators. Each operand is `T` (true) or `F` (false). Each operator is `&` (AND), `|` (OR) or `^` (XOR). Operands and operators alternate, so the string starts and ends with an operand.

Parentheses can group the operators in many ways. Two groupings are different when they group the operators differently. Count the groupings that make the whole expression evaluate to true. Return the count modulo 1000000007.

## Constraints

- `1 <= exp.length <= 199`
- `exp.length` is odd
- `exp` contains only `T`, `F`, `&`, `|` and `^`, in alternating operand and operator positions
