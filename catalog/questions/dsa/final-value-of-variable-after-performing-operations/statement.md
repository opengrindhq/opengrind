A small language has one variable, `X`, which starts at 0. It has four operations. `++X` and `X++` each add one to `X`. `--X` and `X--` each take one away from `X`.

Given the list `operations`, apply them from first to last and return the final value of `X`. `X` is an integer, and it can go below 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= operations.length <= 100`
- Each operation is one of `"++X"`, `"X++"`, `"--X"` or `"X--"`.
