Write the integers from `n` down to `1` in one line, and put an operator between every two neighbours. The operators always come in the same order, and start again after the fourth:

1. `*`, multiply
2. `/`, divide and round down to an integer
3. `+`, add
4. `-`, subtract

Work out the expression by the usual rules, and return its value:

- `*` and `/` come before `+` and `-`.
- Operators of the same rank go from left to right.

For `n = 1` there is no operator, so the value is `1`.

The picture below shows the third example, `n = 9`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
