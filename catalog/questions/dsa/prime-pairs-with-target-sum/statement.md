You are given a whole number `n`. Find every pair of whole numbers `x` and `y` that meets all of these rules:

- `1 <= x <= y <= n`
- `x + y` equals `n`
- both `x` and `y` are prime

A prime is a whole number greater than 1 whose only factors are 1 and itself.

Return the pairs as lists `[x, y]`, ordered by `x` from smallest to largest. Each pair appears once. If no pair meets the rules, return an empty list.

## Constraints

- `1 <= n <= 10^6`
