You are given a list `nums` of 0s and 1s, read as a circle: the last position is next to the first.

One swap exchanges the values at any two positions. They don't have to be neighbours.

Return the fewest swaps that put all the 1s side by side in one unbroken block. The block may run past the last position and carry on at the first. If the 1s already form one block, or there are no 1s, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- Each `nums[i]` is `0` or `1`.
