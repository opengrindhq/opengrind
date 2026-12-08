You are given a list of positive integers. Two positions in the list can be linked when their values share a common factor greater than 1. Links can be chained: a position can reach another one by passing through a series of linked positions. A position is always reachable from itself.

A value of 1 has no factor above 1 to share, not even with another 1.

Decide whether every position can reach every other position this way.

Return `true` if it can, and `false` otherwise. A list with one value is always `true`, because there are no pairs to reach.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
