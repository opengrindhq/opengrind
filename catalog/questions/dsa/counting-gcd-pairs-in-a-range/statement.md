You are given three positive integers `low`, `high` and `g`. Count the ordered pairs `(x, y)` where both `x` and `y` lie in the range from `low` to `high`, inclusive, and the greatest common divisor of `x` and `y` is exactly `g`.

Return that count. Pairs are ordered, so `(x, y)` and `(y, x)` are different pairs. The pair `(x, x)` counts only when `x` equals `g`.

## Constraints

- `1 <= g <= 10^5`
- `1 <= low <= high <= 10^5`
