You have two lists of whole numbers, `nums1` and `nums2`, of the same length. Position `i` pairs `nums1[i]` with `nums2[i]`. The squared difference of a pair is the square of the gap between its two numbers. The sum of squared differences adds these up over every pair.

You may change the numbers one step at a time. Each step adds 1 to a single number or takes 1 away from it. You may make at most `k1` steps in total on `nums1`, and at most `k2` steps in total on `nums2`. The numbers may go negative.

Return the smallest sum of squared differences you can reach.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `0 <= nums1[i], nums2[i] <= 10^5`
- `0 <= k1, k2 <= 10^9`
