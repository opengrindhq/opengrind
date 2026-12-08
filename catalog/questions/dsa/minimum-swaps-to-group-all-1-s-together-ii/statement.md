A circle of `n` positions holds only 0s and 1s. Position `n - 1` is next to position `0`, so a run of consecutive positions may wrap from the end back to the start. A swap exchanges the values at any two positions, near or far apart.

Return the fewest swaps needed so that all the 1s sit in one run of consecutive positions on the circle.

## Constraints

- `1 <= nums.length <= 10^5`
- Each `nums[i]` is `0` or `1`.
