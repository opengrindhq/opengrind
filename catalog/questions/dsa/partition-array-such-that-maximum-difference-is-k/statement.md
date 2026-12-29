You are given a list of whole numbers `nums` and a whole number `k`. Split the numbers into groups, so that every number is in exactly one group.

A group is allowed when its largest number minus its smallest number is at most `k`. A group with a single number is always allowed.

The numbers in a group don't have to be next to each other in `nums`. Each group just keeps its numbers in their original relative order.

Return the fewest groups you can use.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
- `0 <= k <= 10^5`
