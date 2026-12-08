You are given an array of integers `nums`. A subsequence is good when every two neighbouring elements in it differ by exactly 1. A subsequence with a single element is good.

A subsequence keeps the order of the elements it takes, and it is picked by position, so two equal values at different positions give different subsequences.

Add up the element sums of every good subsequence, and return the total modulo 10^9 + 7, because it can grow very large.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
