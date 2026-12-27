You are given an array `nums` of distinct integers. An element is a pivot when both of these hold:

- Every element to its left is smaller than it.
- Every element to its right is greater than it.

The first element has nothing on its left, and the last has nothing on its right. An empty side always passes.

<figure data-figure="question"></figure>

Return the index of the pivot, counting from 0. If there are several, return the leftmost one's index. If there is none, return -1.

## Constraints

- `1 <= nums.length <= 100000`
- `-10^9 <= nums[i] <= 10^9`
- All values in `nums` are distinct.
