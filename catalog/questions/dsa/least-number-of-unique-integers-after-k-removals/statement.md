You are given a list of integers `arr` and an integer `k`. Remove exactly `k` elements from the list. You choose which ones.

Removing an element takes out one copy of its value. A value is still present while at least one copy of it is left.

Return the smallest number of different values that can still be present. If every element is removed, the answer is `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
- `0 <= k <= arr.length`
