You are given an array of integers `arr`. Decide whether two cuts can split it into three parts with equal sums.

<figure data-figure="question"></figure>

- Each part is a run of neighbouring elements, and holds at least one element.
- The three parts together cover the whole array, in its original order.

Return `true` if such a split exists, and `false` otherwise.

## Constraints

- `3 <= arr.length <= 5 * 10^4`
- `-10^4 <= arr[i] <= 10^4`
