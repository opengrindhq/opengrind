You are given a list of `N` integers, `arr`. For each position, add up every element except the one at that position.

Return a new list with these sums, in the same order as `arr`.

<figure data-figure="question"></figure>

Only the position itself is left out: an equal value at another position still counts. If the list has one element, its answer is `0`, because there is nothing else to add.

Elements can be negative, and an answer can be too large for a 32-bit integer.

## Constraints

- `1 <= N <= 10^5`
- `-10^5 <= arr[i] <= 10^5`
