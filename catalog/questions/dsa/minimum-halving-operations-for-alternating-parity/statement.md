You are given an array `nums` of positive integers. One operation picks an index `i` and replaces `nums[i]` with `floor(nums[i] / 2)`. An index can be picked again later. A value can become 0, and 0 counts as even.

Return the minimum number of operations needed so that the array alternates in parity: every two neighbouring values are one even and one odd.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
