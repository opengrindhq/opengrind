You are given an integer `a`. Take every integer `x` from `1` to `10^18`. For each one, work out `lcm(x, a) / x`, where `lcm(x, a)` is the smallest positive number that both `x` and `a` divide.

When `a` is `0`, `lcm(x, 0)` counts as `0`.

<figure data-figure="question"></figure>

Return how many different values of `lcm(x, a) / x` appear.

## Constraints

- `0 <= a <= 10^10`
