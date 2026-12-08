You are given `positions`, a list of `n` integers sorted in non-decreasing order, and `fees`, a list of `n` integers where `fees[j]` is the fee for the position at index `j`. You are also given an integer `k`.

Split the indexes `0` to `n - 1` into at most `k` groups. Each group is a run of neighbouring indexes, so a group covering indexes `j` to `i` has `j <= i`. Every index belongs to exactly one group.

A group covering indexes `j` to `i` costs the squared distance between its two ends plus the fee at its first index: `(positions[i] - positions[j])^2 + fees[j]`. A group holding a single index costs just that index's fee, because its two ends are the same position.

Return the smallest total cost over all ways to split the indexes into at most `k` groups.

## Constraints

- `1 <= positions.length <= 1000`
- `positions` is sorted in non-decreasing order
- `0 <= positions[i] <= 10000`
- `fees.length == positions.length`
- `0 <= fees[i] <= 10^6`
- `1 <= k <= 1000`
