You are given a list of whole numbers, `nums`. You may repeat this step as often as you like: choose two equal values in the list and remove both of them, which forms one pair.

Keep doing this until no two equal values are left.

Return a list of two numbers, `[pairs, leftover]`, where `pairs` is the number of pairs formed and `leftover` is the number of values still in the list.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 100`
