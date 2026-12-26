You are given `nums`, a list of positive integers in any order. A subset is any choice of positions from the list. Two subsets are different when they use different positions, so equal values at different positions make different subsets.

The bitwise OR of a subset is the OR of all its values: in binary, it has a 1 in every place where at least one of them has a 1. A subset of one value has that value as its OR.

Find the largest bitwise OR that a non-empty subset can reach. Return how many non-empty subsets reach that largest OR.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 16`
- `1 <= nums[i] <= 10^5`
