You have `n` models. Model `i` costs `cost[i]`, and its feature mask is `features[i]`, a number from 0 to 3. Bit value 1 means the model has feature A, and bit value 2 means it has feature B, so mask 3 means both.

For each `k` from 1 to `n`, find the least total cost of exactly `k` different models whose masks combine with bitwise OR into 3, so that both features are covered. Return one answer per `k`, in order from `k = 1` to `k = n`. If no set of `k` models covers both features, that answer is -1.

## Constraints

- `2 <= n <= 500`, where `n` is the length of `cost`, and `features` has the same length
- `1 <= cost[i] <= 10^4`
- `0 <= features[i] <= 3`
