You are given a list of distinct integers `arr` and an integer `k`.

`arr` is a sorted list, smallest value first, that has been rotated: some values were moved from its end to its front, keeping their order. It may be rotated by zero, so `arr` can still be sorted.

<figure data-figure="question"></figure>

Return `true` if two different positions in `arr` hold values that add up to `k`. Otherwise return `false`.

Aim for linear time and constant extra space. The tests check only the answer.

## Constraints

- `2 <= arr.length <= 10^4`
- `-10^8 <= arr[i] <= 10^8`
- `-10^8 <= k <= 10^8`
- All values in `arr` are different.
