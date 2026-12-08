A mini interpreter reads a short program, one statement per line, and returns the value of its last line.

Every line but the last is a function definition, written as `def NAME(PARAMS) = BODY`. `PARAMS` is a comma-separated list of names, and it may be empty. `BODY` is an expression.

The last line is an expression with no parameters in scope. Its value is the answer.

An expression is built from these parts:

- Integers in decimal, such as `7`.
- A name with no `(` after it. It stands for the parameter of that name in the function body.
- A call `NAME(ARGS)`, where `ARGS` is a comma-separated list of expressions and may be empty. It runs a function defined on an earlier line.
- `+`, `-` and `*`. `*` binds tighter than `+` and `-`, and `+` and `-` group from left to right.
- A minus sign in front of a number, a name, a call, a bracketed expression or another minus sign, as in `-x`, `-f(2)` or `- -3`.
- Parentheses for grouping.

To make a call, first work out each argument in the caller's scope. Then give each parameter its argument's value and evaluate the body. A name followed by `(` is always a call, even when a parameter has the same name.

Spaces may appear anywhere between tokens. Names are lowercase letters only, and `def` is a keyword, never a name.

Return the value of the last line.

## Constraints

- `1 <= len(lines) <= 100`
- Each line is at most 200 characters.
- Every line but the last is a definition, and the last line is an expression.
- Each name is defined at most once, and no parameter name repeats in one list.
- A function body calls only functions defined on earlier lines, so no function calls itself.
- Every call passes as many arguments as its function has parameters.
- Every value computed, including every intermediate value, fits in a signed 32-bit integer.
- The whole program makes at most 100000 calls in total, counting calls made inside bodies.
