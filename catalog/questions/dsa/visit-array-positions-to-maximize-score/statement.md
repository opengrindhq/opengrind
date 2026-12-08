You have an array of integers `nums` and a positive integer `x`. You start at position 0 and collect `nums[0]` points.

From your current position `i`, you may jump to any later position `j`, where `j > i`. Each position you land on adds its value to your score. When a jump goes from an even value to an odd value, or from an odd value to an even value, you also lose `x` points.

You may stop at any time. Return the largest total score you can reach.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i], x <= 10^6`
