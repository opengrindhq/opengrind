Given three integers `X`, `N` and `M`, multiply `N` copies of `X` together and divide the product by `M`. Return the remainder. In other words, compute `X^N mod M`, where `^` means "to the power".

<figure data-figure="question"></figure>

The answer is always between `0` and `M - 1`.

`N` can be a billion, so a loop that multiplies `N` times is too slow. Aim for O(log N) time and O(1) extra space.

## Constraints

- `1 <= X, N, M <= 10^9`
