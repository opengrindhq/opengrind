You are given an integer array `arr` and an integer `k`. Split `arr` into consecutive pieces of at most `k` elements each. Every element belongs to exactly one piece.

Every element of a piece then turns into the largest value in that piece. The total is the sum of the array after this change.

<figure data-figure="question"></figure>

Return the largest total any split can give. It can be larger than a 32-bit integer holds.

## Constraints

- `1 <= arr.length <= 500`
- `0 <= arr[i] <= 10^9`
- `1 <= k <= arr.length`
