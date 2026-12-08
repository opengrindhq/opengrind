Given a list of non-negative integers, sort it by score. A number's score is the sum of its digits at odd positions. Positions are counted from the left starting at 1, so the first, third, fifth... digits count, and the second, fourth... digits do not.

Order the numbers by score from smallest to largest. If two numbers have the same score, the smaller number comes first. Sort the list in place and return it. Do not use library collections or another array to hold the numbers while sorting. The tests check only the returned list, not this rule.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
