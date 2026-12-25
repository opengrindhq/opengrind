You are given a list of positive integers `nums`. Keep some of them, in their original order, and skip the rest.

Every two numbers that end up side by side must share a digit: at least one digit, from 0 to 9, appears in both. It can be anywhere in each number. For example, 12 and 25 share the digit 2, and equal numbers always share one.

Return how many numbers you can keep at most. Keeping a single number is always allowed.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- Values may repeat.
