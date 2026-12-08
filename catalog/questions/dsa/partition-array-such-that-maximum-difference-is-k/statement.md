You are given a list of whole numbers `nums` and a whole number `k`. Split the numbers into groups. Every number belongs to exactly one group, and each group keeps its numbers in their original relative order.

A group is allowed when its largest number minus its smallest number is at most `k`. A group holding a single number is always allowed.

Return the fewest groups you can use.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
- `0 <= k <= 10^5`
