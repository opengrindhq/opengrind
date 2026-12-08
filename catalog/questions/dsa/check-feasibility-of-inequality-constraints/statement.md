Given a list of inequalities, decide whether one assignment of values to the letters makes every inequality true at the same time.

Each inequality has the form `x op y`, with exactly one space between the three parts. `x` is a variable: a single lowercase letter. `op` is one of `<`, `<=`, `>` or `>=`. `y` is either another variable or an integer constant.

Values can be any real numbers, so they need not be integers, and there are no other limits on them.

Return `true` if some assignment satisfies every inequality, and `false` otherwise.

## Constraints

- `1 <= constraints.length <= 10^5`
- Each string has the form `x op y` with exactly one space between the parts.
- Every variable is a lowercase letter from `a` to `z`.
- A constant is an integer from `-10^4` to `10^4`.
