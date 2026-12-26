You are given two lists of energies, `first` and `second`, each with `n` values.

Pair each value of `first` with a partner from `second`, so that every value of `second` is used in exactly one pair. A value that appears twice counts as two separate values. The cost of a pair is the absolute difference of its two values. The total cost is the sum of the costs of all pairs.

Return the smallest total cost that any pairing can reach.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where both lists have length `n`
- `0 <= first[i] <= 10^9`
- `0 <= second[i] <= 10^9`
