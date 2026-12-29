You are given `positions`, a list of `n` integers in non-decreasing order, and `fees`, a list of `n` integers. You are also given an integer `k`.

Split the indexes `0` to `n - 1` into at most `k` groups. Each group is a non-empty run of neighbouring indexes, and every index belongs to exactly one group.

A group from index `j` to index `i` costs `(positions[i] - positions[j])^2 + fees[j]`: the gap between its two ends, squared, plus the fee at its first index. The other fees in the group are not paid. A group of one index costs just that index's fee.

Return the smallest total cost of all the groups.

<figure data-figure="question"></figure>

## Constraints

- `1 <= positions.length <= 1000`
- `positions` is sorted in non-decreasing order, so values may repeat
- `0 <= positions[i] <= 10000`
- `fees.length == positions.length`
- `0 <= fees[i] <= 10^6`
- `1 <= k <= 1000`, and `k` may be larger than the number of indexes
