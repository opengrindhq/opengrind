You get a list `nums` of integers. The distance between positions `i` and `j` is `|i - j|`, how many steps apart they are.

For each position `i`, add up its distances to every other position that holds the same value. Return the list of these totals, one per position, in order. If no other position holds the same value, the total is 0.

<figure data-figure="question"></figure>

A total can be too large for a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
