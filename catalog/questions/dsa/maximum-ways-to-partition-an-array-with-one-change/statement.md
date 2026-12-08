You are given an array `nums` of length `n`, indexed from 0. An index `p` is a split point when `1 <= p < n` and the sum of the elements before `p` equals the sum of the elements from `p` to the end:

`nums[0] + ... + nums[p - 1]` equals `nums[p] + ... + nums[n - 1]`.

Each split point that works is one way to split the array. You are also given an integer `k`. You may change one element of `nums` to `k`, or change nothing.

Return the largest number of ways to split `nums` that you can reach this way.

## Constraints

- `n == nums.length`
- `2 <= n <= 10^5`
- `-10^5 <= k <= 10^5`
- `-10^5 <= nums[i] <= 10^5`
