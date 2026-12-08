You are given two lists of energies, `first` and `second`, each with `n` values.

Pair each entry of `first` with an entry of `second`, so that every entry of `second` is used in exactly one pair. Entries are told apart by position, so equal values may repeat and still count as separate entries. The cost of a pair is the absolute difference of its two values, and the total cost is the sum of the costs of all pairs.

Return the smallest total cost that any such pairing can reach.

## Constraints

- `1 <= n <= 10^5`, where both lists have length `n`
- `0 <= first[i] <= 10^9`
- `0 <= second[i] <= 10^9`
