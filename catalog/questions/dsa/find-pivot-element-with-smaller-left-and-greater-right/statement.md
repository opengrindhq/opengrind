You are given a list of integers `nums`. An element is a pivot when both of these hold:

- Every element to its left is strictly smaller than it.
- Every element to its right is strictly greater than it.

A side with no elements always passes, so the first or last element can be a pivot too. Values in `nums` may repeat.

<figure data-figure="question"></figure>

Return the value of the pivot. If there is more than one, return the leftmost. If there is none, return `-1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
