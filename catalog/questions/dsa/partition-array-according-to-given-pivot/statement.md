You get a list `nums` of integers and an integer `pivot`. Rearrange the list into three blocks, in this order:

1. the values smaller than `pivot`,
2. the values equal to `pivot`,
3. the values larger than `pivot`.

Inside each block, the values keep the order they had in `nums`. Values may repeat, and a block may be empty, except the equal one.

Return the rearranged list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^6 <= nums[i] <= 10^6`
- `pivot` is equal to at least one of the values in `nums`.
