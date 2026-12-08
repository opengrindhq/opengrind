You are given an array `nums` that holds each of the values from `0` to `nums.length - 1` exactly once, in some order.

Arrange those same values in a loop. Read the arrangement `perm` as a cycle, so the last entry leads back to the first. The cost of a step from `perm[i]` to `perm[i + 1]` is the gap between `perm[i]` and `nums[perm[i + 1]]`. The cost of the whole loop is the sum of these step costs, including the step from the last entry back to the first.

Return the arrangement with the smallest total cost. If several arrangements share that smallest cost, return the one that comes first in lexicographic order.

## Constraints

- `2 <= nums.length <= 14`
- Every value from `0` to `nums.length - 1` appears in `nums` exactly once.
