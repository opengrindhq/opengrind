You're given an array `arr` of `N` integers. Every value is from 0 to `N - 1`, so each value is also a position in the array. Values may repeat.

Change the array in place so that each `arr[i]` becomes the value that was at position `arr[i]`. Every new value comes from the array as it was at the start, before any change.

<figure data-figure="question"></figure>

Return nothing: the changed array is the answer. Aim for `O(1)` extra space. The tests check only the final array, not how much space you use.

## Constraints

- `1 <= N <= 10^4`
- `0 <= arr[i] <= N - 1`
