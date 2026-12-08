Given three integers `X`, `N` and `M`, find the remainder when `X` raised to the power `N` is divided by `M`. In other words, compute `(X ^ N) mod M`.

The answer is always between 0 and `M - 1`, inclusive. Aim for O(log N) time and O(1) extra space. The tests check only the returned value, but the large inputs are far too big for a loop that multiplies N times.

## Constraints

- `1 <= X, N, M <= 10^9`
