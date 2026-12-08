You are given an array `nums`. Score each index from `1` up to the second-to-last index, since only those have a neighbour on both sides. The score of an index `i` is:

- 2, if `nums[i]` is strictly greater than every value before it and strictly less than every value after it.
- 1, if the score of 2 does not apply and `nums[i - 1] < nums[i] < nums[i + 1]`.
- 0, otherwise.

Return the sum of all these scores.

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
