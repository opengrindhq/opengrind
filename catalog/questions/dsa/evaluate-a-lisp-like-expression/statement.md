You are given a string `expression` in a small Lisp-like syntax. Evaluate it and return the integer it produces.

An expression is one of these:

- An integer, which may be negative.
- A variable name, whose value comes from the nearest binding of that name (see below).
- `(let v1 e1 v2 e2 ... vk ek body)`: the word `let`, then one or more pairs of a name and an expression, then one final expression called the body. The pairs are handled in order, and each one binds its name to the value of its expression. The value of the whole `let` is the value of the body.
- `(add e1 e2)`: the sum of the two expressions.
- `(mult e1 e2)`: the product of the two expressions.

A name starts with a lowercase letter and then has zero or more lowercase letters or digits. The words `let`, `add` and `mult` are never used as names.

When a name is read, the nearest `let` that binds it decides the value. A binding made by a `let` stops applying when that `let` ends, so the outer value comes back afterwards. A binding in a deeper `let` hides an outer one with the same name while it is in force.

Tokens are separated by single spaces, with no leading or trailing spaces. The expression is valid and evaluates to an integer, and every intermediate result fits in a 32-bit signed integer.

## Constraints

- `1 <= expression.length <= 2000`
- Every expression is valid, as described above.
