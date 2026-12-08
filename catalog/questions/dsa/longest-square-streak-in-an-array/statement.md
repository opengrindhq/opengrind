You are given a list of whole numbers. A group of values from the list counts as a streak when it has at least two values, and when, after sorting the group from smallest to largest, every value after the first is the square of the value just before it.

Values are picked, not moved: you may skip any positions, and the order in which values appear in the list does not matter for a streak. Return the number of values in the longest streak you can build from the list. If no streak of two or more values exists, return -1.

## Constraints

- `2 <= nums.length <= 10^5`
- `2 <= nums[i] <= 10^5`
