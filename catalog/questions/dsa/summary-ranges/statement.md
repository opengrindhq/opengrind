You are given a list of distinct integers in ascending order. Split the list into the fewest blocks where each block holds numbers that go up by exactly one each step. Two neighbouring blocks never join up.

Write each block as text. A block of one number is just that number, such as `"7"`. A longer block shows its first and last number with `->` between them, such as `"0->2"`.

Return the blocks as a list of strings, in the same order as the input. An empty input gives an empty list.

## Constraints

- `0 <= nums.length <= 20`
- `-2^31 <= nums[i] <= 2^31 - 1`
- All values in `nums` are distinct.
- `nums` is sorted in ascending order.
