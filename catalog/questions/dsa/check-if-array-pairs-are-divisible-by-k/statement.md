You get a list of integers `arr` and an integer `k`. The list has an even number of values.

Split the list into pairs. Every value must be in exactly one pair, and the two values of each pair must add up to a multiple of `k`. The multiple can be zero or negative. Paired values can sit anywhere in the list.

<figure data-figure="question"></figure>

Return `true` if the list can be split this way, and `false` if it can't.

## Constraints

- `2 <= arr.length <= 10^5`
- `arr.length` is even
- `-10^9 <= arr[i] <= 10^9`
- `1 <= k <= 10^5`
