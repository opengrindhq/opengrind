You are given a list `nums` of digits, each from `0` to `9`.

Keep reducing the list until one number is left. In each round, every pair of neighbouring entries gives one new entry: their sum, taken modulo `10`. The new entries keep the order of the pairs. So each round leaves the list one entry shorter.

Return the number that is left at the end. If the list starts with a single entry, that entry is the answer.

## Constraints

- `1 <= nums.length <= 10^3`
- `0 <= nums[i] <= 9`
