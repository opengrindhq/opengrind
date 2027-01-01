You are given a list of positive integers `nums`. Keep some of them, in their original order, and drop the rest.

The kept list is good when the sums of its neighbours are all even, or all odd. Neighbours are two numbers next to each other in the kept list, even if other numbers stood between them in `nums`.

Return the largest number of elements a good list can have. Numbers may repeat. Any two numbers make a good list, because they have only one sum.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `1 <= nums[i] <= 10^7`
