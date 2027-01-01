You get a list of positive whole numbers, `nums`. Every index starts unmarked.

In one move, pick two different unmarked indices `i` and `j` where `2 * nums[i] <= nums[j]`, and mark them both. You may make as many moves as you like, in any order.

<figure data-figure="question"></figure>

Return the largest number of indices that can end up marked. If no move is possible, return `0`.

Values may repeat, and `nums` may come in any order.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
