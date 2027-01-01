You get two lists of whole numbers, `nums` and `divisors`.

Each divisor gets a score: the count of positions in `nums` whose value it divides evenly. Each position counts on its own, so equal values at different positions each add one. Divisors may repeat too.

<figure data-figure="question"></figure>

Return the divisor with the highest score. If several divisors share the highest score, return the smallest of them. This holds even when the highest score is 0.

## Constraints

- `1 <= nums.length, divisors.length <= 1000`
- `1 <= nums[i], divisors[i] <= 10^9`
