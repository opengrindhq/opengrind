You are given a list of positive integers. A subset is any choice of positions from the list. Two subsets are different when they use different positions, so equal values at different positions make different subsets.

The bitwise OR of a subset is the OR of all the values it contains.

Find the largest bitwise OR that a non-empty subset can reach. Return how many non-empty subsets reach that largest OR.

## Constraints

- `1 <= nums.length <= 16`
- `1 <= nums[i] <= 10^5`
