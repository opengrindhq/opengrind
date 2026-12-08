A sequence zigzags when each step goes strictly up or strictly down, and the steps alternate between the two. A single value zigzags. Two values that differ also zigzag. Two equal neighbours do not, because a step of zero is neither up nor down.

A subsequence keeps some of the values, in their original order, and drops the rest.

Given a list of whole numbers, return the length of the longest subsequence that zigzags.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 1000`
