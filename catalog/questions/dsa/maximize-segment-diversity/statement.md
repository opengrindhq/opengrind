Given a list of integers `values` and an integer `k`, split the list into exactly `k` parts. Each part is a non-empty, contiguous block. The parts keep the list's order and together cover all of it, without overlap.

The score of a part is the number of different values in it. A value that appears in two parts counts once in each.

<figure data-figure="question"></figure>

Return the largest possible sum of the scores of the `k` parts.

## Constraints

- `1 <= k <= values.length <= 100`
- `1 <= values[i] <= 10^9`
