You are given `nums`, a sorted list of integers with no repeats. Split it into blocks. In a block, the numbers go up by exactly one each step. Use as few blocks as possible.

Write each block as text:

- A block of one number is just that number, such as `"7"`.
- A longer block is its first and last number with `->` between them, such as `"0->2"`.

Return the blocks as a list of strings, in the same order as the numbers. If `nums` is empty, return an empty list.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= nums.length <= 20`
- `-2^31 <= nums[i] <= 2^31 - 1`
- All values in `nums` are distinct.
- `nums` is sorted in ascending order.
