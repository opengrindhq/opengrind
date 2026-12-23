Take the digits 1 to `n`. Writing them in a row, each used once, makes an arrangement. List every arrangement in order from smallest to largest, and count positions from 1.

Given `n` and a position `k`, return the arrangement at position `k` as a string of digits. That position always exists.

The picture shows the list for `n = 3` and marks position `k = 5`. The answer there is `"312"`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 9`
- `1 <= k <= n!`, the number of arrangements
