Given an integer array `nums` and a number `target`, pick any group of positions from `nums`, where the group is not empty. The chosen values keep their original order. Equal values at different positions make different groups.

A group is good when the smallest value in it plus the largest value in it is no more than `target`. A group holding one value is good when twice that value is no more than `target`.

Report how many good groups there are, modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= target <= 10^6`
