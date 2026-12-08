You are given three integers `a`, `b` and `c`. Split the `c` apples into two parts: `x` apples go to the first basket and `y` apples to the second. Every apple must be used, and both parts are non-negative integers, so `x + y = c`.

Count the splits where the first basket ends with strictly more apples than the second, `a + x > b + y`. Two splits are different when their `x` values differ.

Return that count.

## Constraints

- `0 <= a, b, c <= 10^9`
