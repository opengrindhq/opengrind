You get `nums`, a list of integers. Call the list good when its length is even and, for every pair of positions 0 and 1, 2 and 3, 4 and 5, and so on, the two values in the pair differ. An empty list counts as good.

You may delete any elements. Each deletion shifts the elements to its right one place to the left, while the elements to its left stay where they are.

Return the fewest deletions that make the list good.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
