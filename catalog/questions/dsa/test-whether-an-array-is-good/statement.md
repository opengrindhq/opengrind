You get an array of positive whole numbers. Pick an integer for each element, and it may be positive, negative or zero. Multiply every element by its own pick, then add all the products together.

The array is good when some choice of picks makes that total exactly 1. Return `true` if the array is good, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
