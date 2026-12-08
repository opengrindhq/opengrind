Three numbers are given: `zero`, `one` and `limit`, each at least 1.

A list of 0s and 1s counts as stable when it has exactly `zero` zeros and exactly `one` ones, and every subarray longer than `limit` contains at least one 0 and at least one 1.

Return how many stable lists exist. The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= zero, one, limit <= 1000`
