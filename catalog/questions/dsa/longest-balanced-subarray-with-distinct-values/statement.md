You are given a list `nums`. Each item is a pair `[category, val]`: a category, which is 0, 1 or 2, and a value.

<figure data-figure="question"></figure>

A subarray is a run of one or more pairs next to each other. It is balanced when both of these hold:

- It has the same number of pairs of each category.
- No value appears twice in it, not even in pairs of different categories.

Return the length of the longest balanced subarray: how many pairs it holds. If there is none, return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `nums[i].length == 2`
- `0 <= nums[i][0] <= 2`
- `0 <= nums[i][1] <= 10^9`
