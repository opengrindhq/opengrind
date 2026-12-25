You are given an array `nums` of integers, each 0 or more. Numbers can repeat.

In one operation, you:

1. Choose an integer `x` above 0 that is at most the smallest number above 0 in `nums` right now.
2. Subtract `x` from every number above 0 in `nums`. A number that is 0 stays 0.

Return the fewest operations that make every number in `nums` equal to `0`. If they are all `0` already, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(nums) <= 100`
- `0 <= nums[i] <= 100`
