You are given an array `nums` of non-negative integers. Values may repeat.

Pick any two entries and combine them with bitwise XOR (exclusive or). XOR puts a 1 in each binary place where the two numbers differ, and a 0 where they match. You may pick the same entry twice, which gives 0.

Return the largest XOR value that any such pair can give.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2 * 10^5`
- `0 <= nums[i] <= 2^31 - 1`
