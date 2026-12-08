Evaluate an arithmetic expression given as a string, and return its value. The string holds non-negative integers, the operators `+` and `-`, parentheses and spaces. Spaces can appear anywhere and do not change the value.

A `-` can be a sign in front of a number or a group, as in `-3` or `-(2 + 5)`. A `+` is never a sign. Two operators never sit next to each other, so `1 - -2` is not a valid input.

Do not use any built-in function that evaluates a string as an expression.

## Constraints

- `1 <= s.length <= 300000`
- `s` holds digits, `+`, `-`, `(`, `)` and spaces.
- `s` is a valid expression.
- A `+` is never a sign, and no two operators are next to each other.
- Every number, and every running result, fits in a 32-bit signed integer.
