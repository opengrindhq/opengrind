You are given an array of integers `nums` and two integers, `k` and `m`.

Choose exactly `k` subarrays of `nums` that share no element. A subarray is a run of neighbouring elements, and each one you choose must be at least `m` elements long. Two chosen subarrays may touch, and some elements may be left out.

Return the largest total of the sums of the chosen subarrays. It can be negative, since you must choose all `k` even when every sum is below zero.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2000`
- `-10^4 <= nums[i] <= 10^4`
- `1 <= m <= 3`
- `1 <= k`
- `k * m <= nums.length`
