You are given an array `nums` of positive integers. Values may repeat. Split it into two arrays, `nums1` and `nums2`. Every element goes into exactly one of them, and neither may be empty. The elements can go to either side in any combination.

The value of a split is the absolute difference between the largest element of `nums1` and the smallest element of `nums2`.

<figure data-figure="question"></figure>

Return the smallest value that any split can have.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
