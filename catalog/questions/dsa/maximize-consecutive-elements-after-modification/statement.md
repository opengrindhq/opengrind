You are given an array `nums` of positive integers.

Before picking anything, you may raise each element by at most 1. You choose separately for every element whether to raise it.

After that, pick one or more elements of the changed array so that their values, sorted from smallest to largest, each go up by exactly 1 from the one before. For example, 2, 3, 4 counts, while 2, 3, 5 and 6, 6, 7 do not.

Return the largest number of elements you can pick.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
