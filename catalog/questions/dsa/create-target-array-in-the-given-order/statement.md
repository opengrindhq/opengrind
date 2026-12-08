You are given two lists of integers, `nums` and `index`, of the same length. Start with an empty target list.

Go through the pairs from left to right. For each pair, put `nums[i]` into the target list at position `index[i]`. Values already there from that position onward move one place to the right.

Return the final target list. Every placement is valid, so no position is ever past the end of the list.

## Constraints

- `1 <= nums.length <= 100`
- `index.length == nums.length`
- `0 <= nums[i] <= 100`
- `0 <= index[i] <= i`
