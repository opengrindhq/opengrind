You are given a list of integers `nums`. Pick some of its elements, keeping their original order, to form a subsequence. The gap between two neighbours in the subsequence is the absolute difference of their values.

A subsequence is valid when its gaps never grow: each gap is at most the gap before it. Equal gaps are allowed. A subsequence with one or two elements is always valid.

Return the largest length of a valid subsequence.

## Constraints

- `2 <= nums.length <= 10^4`
- `1 <= nums[i] <= 300`
