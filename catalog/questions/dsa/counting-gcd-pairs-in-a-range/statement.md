You are given three positive integers `low`, `high` and `g`. Count the ordered pairs `(x, y)` where `x` and `y` are both integers from `low` to `high`, inclusive, and their greatest common divisor (gcd) is exactly `g`.

<figure data-figure="question"></figure>

The order matters: `(x, y)` and `(y, x)` are two pairs when `x` and `y` differ. The two numbers may also be the same. The gcd of `x` and `x` is `x`, so `(x, x)` counts only when `x` is `g`.

Return the count, or `0` if there is no such pair. It can be too large for a 32-bit integer.

## Constraints

- `1 <= g <= 10^5`
- `1 <= low <= high <= 10^5`
