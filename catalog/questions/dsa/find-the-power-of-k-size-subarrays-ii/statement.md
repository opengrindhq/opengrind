You are given a list of whole numbers nums and a whole number k. Look at every block of k values that sit next to each other in nums, one block for each starting position. Neighbouring blocks overlap.

The power of a block is its largest value, if every value in the block is exactly one more than the value before it, in order. Otherwise the power of the block is -1.

Return a list with the power of each block, from the first block to the last. The list has one entry for every block, so its length is the number of positions where a block of k values fits.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= k <= nums.length`
