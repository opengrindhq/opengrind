You get a list of integers, `nums`. A block is a group of neighbouring numbers in the list.

A block is strictly increasing when each number in it is larger than the one before it. Equal neighbours don't count. A single number is always strictly increasing.

<figure data-figure="question"></figure>

Find two blocks that sit side by side, have the same length `k`, and are both strictly increasing. If the first starts at position `a`, the second starts at position `a + k`. Both must fit inside the list.

Return the largest `k` for which such a pair exists. Only the length is returned, not the position.

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `-10^9 <= nums[i] <= 10^9`
