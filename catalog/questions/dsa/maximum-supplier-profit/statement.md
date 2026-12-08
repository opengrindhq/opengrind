You have a list `arr` of positive integers, one per pile. Pile `i` starts with `arr[i]` items.

You must make exactly `m` picks. Each pick takes one item from a pile that still has items. The pick earns profit equal to that pile's current number of items, and then the pile loses one item.

Return the largest total profit you can get from exactly `m` picks.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
- `1 <= m <= 10^5`
- `m` is at most the sum of all values in `arr`
