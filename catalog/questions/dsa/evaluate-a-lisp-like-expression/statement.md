You are given a string `expression`, written in a small Lisp-like language: every operation stands in front of its values. Return the integer it evaluates to.

An expression is one of these:

- An integer, which may be negative.
- A variable name.
- `(add e1 e2)`: the sum of two expressions.
- `(mult e1 e2)`: the product of two expressions.
- `(let v1 e1 v2 e2 ... vk ek body)`: one or more pairs of a name and an expression, then one last expression, the body. Each pair gives its name the value of its expression. The value of the `let` is the value of its body.

How names get their values:

- The pairs of a `let` are handled in order, so an expression can use the names set before it.
- A `let` can set the same name twice. The later value replaces the earlier one.
- A name set by a `let` has that value only inside that `let`. If several open `let`s set the same name, the innermost one counts. When that `let` ends, the outer value is back.

<figure data-figure="question"></figure>

A name is a lowercase letter, then zero or more lowercase letters or digits. `let`, `add` and `mult` are never used as names.

## Constraints

- `1 <= expression.length <= 2000`
- The expression is always valid, and every name has a value when it is read.
- Parts are separated by single spaces, with no space after `(`, before `)`, or at either end.
- Every value along the way, and the answer, fits in a 32-bit signed integer.
