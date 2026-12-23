You are given a string `s` that holds an arithmetic expression. Return its value.

The expression is made of non-negative integers, `+`, `-`, parentheses and spaces.

<figure data-figure="question"></figure>

- A `-` can also be a sign in front of a number or a group, as in `-3` or `-(7 - 2)`. A `+` is never a sign.
- Two operators never follow each other, even with spaces between them. `1 - -2` is not a valid input, but `1 - (-2)` is.
- Spaces do not change the value. They never split a number.

Do not use a built-in function that evaluates a string as an expression.

## Constraints

- `1 <= s.length <= 300000`
- `s` holds only digits, `+`, `-`, `(`, `)` and spaces.
- `s` is a valid expression.
- Every number, and every running result, fits in a 32-bit signed integer.
