You are given an integer `n`. In one step, replace `n` with the sum of its prime factors. A prime that divides `n` several times is added that many times: 12 = 2 × 2 × 3 becomes 2 + 2 + 3 = 7.

Repeat the step on each new value. The picture below follows `n = 15`.

<figure data-figure="question"></figure>

Return the smallest value `n` ever has, counting the one you start with.

## Constraints

- `2 <= n <= 10^5`
