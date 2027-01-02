You are given a non-empty array of integers `nums`. A subarray is a run of one or more neighbouring elements.

The value of a subarray is its first element plus its last element, minus the sum of the elements between them. Two elements have nothing between them, so their value is just their sum. A subarray of one element is worth that element, counted once.

<figure data-figure="question"></figure>

Return the largest value of any subarray. It can be negative.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
