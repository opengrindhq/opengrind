You are given a short program as a list of `lines`, one statement per line. Return the value of its last line.

<figure data-figure="question"></figure>

Every line but the last defines a function, written `def NAME(PARAMS) = BODY`. `PARAMS` is a list of names separated by commas, and it may be empty. `BODY` is an expression.

The last line is an expression. It has no parameters to use.

An expression is built from these parts:

- **A number**, such as `7`.
- **A name** with no `(` after it. It is a parameter of the function whose body it is in, and stands for that parameter's value.
- **A call**, `NAME(ARGS)`. `ARGS` is a list of expressions separated by commas, and it may be empty.
- **`+`, `-` and `*`.** `*` is worked out before `+` and `-`. Signs of the same rank are worked out from left to right.
- **A minus sign in front** of a number, a name, a call, a bracketed expression or another minus sign, as in `-x`, `-f(2)` or `- -3`. It applies only to what comes right after it, so `-x + 1` is `(-x) + 1`.
- **Parentheses** for grouping.

To make a call, work out each argument first. Then give each parameter the argument in the same place, and work out the body. The body can use only its own function's parameters.

A name followed by `(` is always a call, even when a parameter has the same name.

There may be spaces between any two parts of a line. Names are made of lowercase letters, and `def` is never used as a name.

## Constraints

- `1 <= len(lines) <= 100`
- Each line has at most 200 characters, and every line is well formed.
- No function is defined twice, and no parameter name repeats in one list.
- A body calls only functions defined on earlier lines, so no function calls itself.
- Every call has as many arguments as its function has parameters.
- Every value worked out along the way fits in a signed 32-bit integer.
- Running the program makes at most 100000 calls, counting calls made inside bodies.
