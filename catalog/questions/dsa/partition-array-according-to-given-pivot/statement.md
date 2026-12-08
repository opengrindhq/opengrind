You get a list `nums` of integers and a number `pivot` that appears somewhere in `nums`.

Rearrange the list so that:

- every value smaller than `pivot` comes before every value larger than `pivot`,
- every value equal to `pivot` sits between those two blocks,
- the values inside each block keep the order they had in the original list.

Return the rearranged list.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^6 <= nums[i] <= 10^6`
- `pivot` is equal to one of the values in `nums`.
