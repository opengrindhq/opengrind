A sequence `F` starts with two ones: `F(0) = 1` and `F(1) = 1`. Every later term comes from the two terms before it:

`F(k) = 2 × F(k - 1) + 3 × F(k - 2)`

<figure data-figure="question"></figure>

Given `n`, return the remainder when `F(n)` is divided by `10^9 + 7`.

## Constraints

- `1 <= n <= 10^9`
