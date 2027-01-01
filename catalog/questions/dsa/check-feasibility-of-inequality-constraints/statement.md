You are given a list of inequalities. Decide whether you can give each letter a value so that every inequality is true at the same time.

Each inequality is a string `x op y`, with exactly one space between its parts:

- `x` is a variable, one lowercase letter.
- `op` is `<`, `<=`, `>` or `>=`.
- `y` is a variable or an integer.

A variable has the same value everywhere it appears. Values can be any real numbers, such as 7.5 or -2.

Return `true` if some set of values makes every inequality true, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= constraints.length <= 10^5`
- Every variable is a lowercase letter from `a` to `z`.
- `x` and `y` may be the same variable.
- An integer `y` is from `-10^4` to `10^4`.
