You are given an array `nums` of positive integers, indexed from 0.

One move: pick a position `i` where `nums[i]` is at most `nums[i + 1]`. Add `nums[i]` into `nums[i + 1]`, then remove `nums[i]` from the array. You may make as many moves as you like, in any order.

Return the largest value that can be left in the array at the end.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
