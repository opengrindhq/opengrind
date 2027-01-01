You are given three integers `A`, `B` and `K`. Count the integers `N` from `A` to `B`, both included, for which both of these hold:

- `N` is a multiple of `K`.
- The digits of `N` add up to a prime number.

Return that count. If no number qualifies, return 0.

<figure data-figure="question"></figure>

A prime number is greater than 1 and can be divided only by 1 and itself. So a digit sum of 1 does not count.

## Constraints

- `1 <= A <= B <= 10^9`
- `1 <= K <= 100`
