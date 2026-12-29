You have two lists of integers, `nums1` and `nums2`, of the same length. Position `i` pairs `nums1[i]` with `nums2[i]`. The gap of a pair is the distance between its two numbers, and its squared difference is the gap times itself. The sum of squared differences adds these up over every pair.

You may change the numbers one step at a time. A step adds 1 to one number or takes 1 away from it. You may make at most `k1` steps in total on `nums1`, and at most `k2` steps in total on `nums2`. You don't have to use them all, and a number may go below 0.

Return the smallest sum of squared differences you can reach.

<figure data-figure="question"></figure>

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `0 <= nums1[i], nums2[i] <= 10^5`
- `0 <= k1, k2 <= 10^9`
