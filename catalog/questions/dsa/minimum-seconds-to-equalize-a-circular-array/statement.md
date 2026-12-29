You have `n` slots in a circle, numbered from `0` to `n - 1`. Slot `i` holds the value `nums[i]`. Slot `0` and slot `n - 1` are neighbours, like any two slots with consecutive numbers.

Every second, all slots update at the same time. Each slot either keeps its value, or takes the value of its left or right neighbour. It always reads the values from before that second, never the new ones.

Return the fewest seconds until every slot can hold the same value. If they already match, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n == nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
