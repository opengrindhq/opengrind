You are given an array `nums` of distinct positive integers, and a list `operations` of pairs `[old, new]`.

Apply the operations in order. In each one, the value `old` in the array is replaced by `new`. When an operation runs, `old` is always in the array and `new` is not.

Return the array after all the operations.

## Constraints

- `1 <= nums.length, operations.length <= 10^5`
- `1 <= nums[i], operations[i][0], operations[i][1] <= 10^6`
- The values in `nums` are distinct.
- Each operation's `old` is in the array when it runs, and its `new` is not.
