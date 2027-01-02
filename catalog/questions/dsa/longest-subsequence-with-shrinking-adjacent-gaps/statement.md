You are given a list of integers `nums`. Keep some of them, in their original order. The gap between two neighbours among the kept numbers is the absolute difference of their values.

The kept numbers are valid when the gaps never grow: each gap is at most the gap before it. Equal gaps are allowed. One or two numbers are always valid.

<figure data-figure="question"></figure>

Return the largest count of numbers you can keep.

## Constraints

- `2 <= nums.length <= 10^4`
- `1 <= nums[i] <= 300`
