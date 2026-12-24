You are given a list `nums` of different positive integers.

Two numbers are linked when they share a factor greater than 1. In other words, their greatest common divisor is greater than 1.

Two numbers are in the same group when you can get from one to the other by following links. They don't have to be linked directly. A number with no links is a group of one.

Return how many numbers are in the largest group.

The picture shows the fourth example, with a line for each link.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] <= 10^5`
- All values in `nums` are different.
