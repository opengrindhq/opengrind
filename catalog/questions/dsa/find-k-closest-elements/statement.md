You get a list of integers `arr`, sorted in ascending order, and two integers `k` and `x`. Return the `k` values of the list that are nearest to `x`, in ascending order.

The distance of a value `v` from `x` is `|v - x|`. When two values are the same distance from `x`, the smaller one counts as nearer.

<figure data-figure="question"></figure>

Values may repeat, and each entry of the list can be picked once. `x` doesn't have to be in the list.

## Constraints

- `1 <= k <= arr.length <= 10^4`
- `arr` is sorted in ascending order.
- `-10^4 <= arr[i], x <= 10^4`
