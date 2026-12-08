Two prices are known for the first two days: `a` and `b`. Each later day's price is built from the two days just before it. Add those two prices together, then also add the product of those two prices.

Given `a`, `b` and a day number `n`, return the price on day `n`, as the remainder when divided by `10^9 + 7`.

## Constraints

- `1 <= a, b <= 10^9`
- `3 <= n <= 5000`
