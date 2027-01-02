You get a list `x` of `N` integers. Values may repeat. You may put them in any order.

Positions are numbered from 0 to `N - 1`. Once the values are in an order `a`, each position `i` adds `(a[i] - i)^2` to a total.

Return the largest total that any order of the values can reach. The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 10^4`
- `1 <= x[i] <= 10^5`
- The answer can be about `10^14`, so use a 64-bit integer.
