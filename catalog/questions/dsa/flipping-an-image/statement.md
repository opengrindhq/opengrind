You get a square grid `image`, `n` by `n`, where every value is `0` or `1`. Return the grid after two changes:

1. **Flip** each row left to right, which means reverse it. The row `[1, 1, 0]` becomes `[0, 1, 1]`.
2. **Invert** every value: each `0` becomes a `1`, and each `1` becomes a `0`. The row `[0, 1, 1]` becomes `[1, 0, 0]`.

The rows themselves stay in the same order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 20`
- Each value in the grid is `0` or `1`.
