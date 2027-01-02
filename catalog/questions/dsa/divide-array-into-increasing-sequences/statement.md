You are given an array `nums` of positive integers and an integer `k`. The array is non-decreasing: no element is smaller than the one before it, and values may repeat.

Decide whether `nums` can be split into one or more subsequences so that:

- every element goes into exactly one subsequence,
- each subsequence is strictly increasing,
- each subsequence has at least `k` elements.

A subsequence keeps the order of the elements it takes, but they don't need to be next to each other in `nums`.

Return the string `"YES"` if such a split exists, and `"NO"` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^6`
- `1 <= k <= nums.length`
- `1 <= nums[i] <= 10^6`
- `nums` is non-decreasing
