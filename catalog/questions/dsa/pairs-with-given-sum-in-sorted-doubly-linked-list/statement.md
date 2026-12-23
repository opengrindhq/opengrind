A doubly linked list holds distinct positive integers, sorted from smallest at the head to largest at the tail. You get its values in that order as an array, `values`, and a target sum, `k`.

Find every pair of different nodes whose values add up to `k`.

<figure data-figure="question"></figure>

Return each pair as `[a, b]`, with the smaller value first. Order the pairs by `a`, smallest first. If no pair adds up to `k`, return an empty list.

## Constraints

- `0 <= values.length <= 10^5`
- `1 <= values[i] <= 10^6`
- `values` is strictly increasing.
- `1 <= k <= 2 * 10^6`
