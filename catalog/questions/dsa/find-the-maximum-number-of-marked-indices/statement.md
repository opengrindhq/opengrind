You get a list of positive whole numbers. Any number of times, you may pick two different indices that are both still free, `i` and `j`, provided `2 * nums[i] <= nums[j]`. Picking them marks both indices, and a marked index can never be picked again.

Return the largest number of indices you can mark this way.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
