You are given an array `nums` of positive integers and an integer `k`. Put every element in exactly one of two groups, group one or group two. A group may be empty, and its sum is then 0.

<figure data-figure="question"></figure>

A split is great when both groups have a sum of at least `k`. Return the number of great splits, modulo `10^9 + 7`.

Two splits are different when some element is in a different group. So swapping the two groups gives a different split, and equal values at different positions are different elements. If no split is great, return 0.

## Constraints

- `1 <= nums.length, k <= 1000`
- `1 <= nums[i] <= 10^9`
