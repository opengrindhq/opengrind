A hidden function `f(x, y)` takes two positive integers and returns a whole number. You can't see its formula, but you can call it as `fn.f(x, y)`.

Raising either input always raises the result, so the function is strictly increasing in `x` and strictly increasing in `y`.

Given a target `z`, return every pair `[x, y]` of positive integers for which `f(x, y)` equals `z`. The pairs can come back in any order.

Each test uses one of nine hidden formulas, chosen by the judge.

## Constraints

- `1 <= z <= 100`
- Every pair in the answer has `1 <= x, y <= 1000`.
- For any `1 <= x, y <= 1000`, `f(x, y)` fits in a 32-bit signed integer.
- `fn` is one of the nine hidden formulas.
