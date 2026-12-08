You are given a list of integers `nums` and an integer `passes`. Sort the list in rounds, but stop after `passes` rounds instead of finishing.

In round 1, find the smallest value in the whole list and swap it into position 0. In round 2, find the smallest value from position 1 onward and swap it into position 1. If the smallest value appears more than once in the part being scanned, use the leftmost one. Keep going the same way: round k fills position k - 1.

Return the list as it stands after exactly `passes` rounds. Do not change the input list.

## Constraints

- `1 <= nums.length <= 2000`
- `-10^9 <= nums[i] <= 10^9`
- `0 <= passes <= nums.length`
