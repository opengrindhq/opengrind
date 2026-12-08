You may repeat this move any number of times: pick a contiguous block of the array and replace the whole block with one element equal to the sum of its values. Replacing a block of one element changes nothing.

Return the largest length the array can reach after these moves, if the final array must be non-decreasing. Every element of the final array is the sum of a contiguous block of the original array, and those blocks cover the original array in order.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
