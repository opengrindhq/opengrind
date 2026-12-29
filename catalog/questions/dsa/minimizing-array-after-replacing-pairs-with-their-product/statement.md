You are given a row of whole numbers `nums` and a limit `k`. Each number is 0 or more, and numbers can repeat.

In one move, pick two numbers that sit next to each other and replace them with their product. The move is allowed only when that product is at most `k`. The product takes their place in the row, so later moves can use it.

<figure data-figure="question"></figure>

You can make any number of moves, in any order, or none. Return the shortest length the row can reach.

A number in `nums` can be above `k` from the start. It simply stays until a move uses it.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^4`
- `1 <= k <= 10^9`
