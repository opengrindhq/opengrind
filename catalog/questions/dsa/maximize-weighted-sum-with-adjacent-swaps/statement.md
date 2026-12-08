You are given an array `arr` of integers. Index `i` starts at 0, so the score of an array is the sum of `arr[i] * (i + 1)` over every index `i`.

You may swap two neighbouring elements, meaning the values at indices `i` and `i + 1`. Each element may take part in at most one swap, so the swaps you make never share an index.

Return the largest score you can reach by making any set of these swaps, including no swaps at all.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^4 <= arr[i] <= 10^4`
