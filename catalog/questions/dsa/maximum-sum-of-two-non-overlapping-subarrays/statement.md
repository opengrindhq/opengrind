You are given an array `nums` of non-negative integers, and two lengths, `first_len` and `second_len`.

Choose two subarrays. A subarray is a run of consecutive elements. One subarray has length `first_len` and the other has length `second_len`. They must not share any position. The `first_len` subarray may come before or after the `second_len` one.

Return the largest total of the elements in the two subarrays.

## Constraints

- `1 <= first_len, second_len <= 1000`
- `2 <= first_len + second_len <= 1000`
- `first_len + second_len <= nums.length <= 1000`
- `0 <= nums[i] <= 1000`
