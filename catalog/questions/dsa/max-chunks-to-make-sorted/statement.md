You get a list `arr` of `n` integers. It holds each value from 0 to `n - 1` exactly once, in any order.

Cut `arr` into pieces of neighbouring items. Each piece has at least one value, and one piece holding the whole list is allowed. Then sort each piece on its own and join the pieces in their original order. The result must be the whole list in increasing order.

Return the largest number of pieces you can cut `arr` into.

<figure data-figure="question"></figure>

## Constraints

- `n == arr.length`
- `1 <= n <= 10`
- `0 <= arr[i] < n`
- All the values in `arr` are different.
