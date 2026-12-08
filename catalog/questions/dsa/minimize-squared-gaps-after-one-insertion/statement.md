Given an array of integers `nums`, the cost is the sum of `(nums[i] - nums[i - 1])^2` for every index `i` from 1 to `nums.length - 1`.

You may make exactly one move: insert any integer at any position in the array, including before the first element or after the last. The cost is then computed on the new array.

Return the smallest cost you can reach with that one insertion.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
