Given a list of integers `values` and an integer `k`, split the list into exactly `k` parts. Each part is a non-empty, contiguous block, the parts are taken in order, and together they cover the whole list without overlap.

The score of a part is the number of different values in it. Return the largest possible sum of the scores of the `k` parts.

## Constraints

- `1 <= k <= values.length <= 100`
- `1 <= values[i] <= 10^9`
