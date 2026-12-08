Each range `[start, end]` covers every whole number from `start` to `end`, both included. You are given a list `ranges` of these ranges.

Split the ranges into a first group and a second group, where either group may be empty, so that:

- every range is in exactly one group
- any two ranges that share at least one whole number are in the same group

Two ranges share a number when some whole number lies in both. For example, `[1, 3]` and `[3, 5]` share 3, but `[1, 3]` and `[4, 5]` do not.

Return how many ways you can do this. Ranges are told apart by their place in the list, so equal ranges count as separate ranges, and swapping the two groups gives a different way. The answer can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= ranges.length <= 10^5`
- `ranges[i].length == 2`
- `0 <= ranges[i][0] <= ranges[i][1] <= 10^9`
