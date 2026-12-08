You are given an array of integers `arr`. Count the triples of indices `(i, j, k)` with `0 <= i < j <= k < arr.length` for which the XOR of the values from index `i` up to index `j - 1` equals the XOR of the values from index `j` up to index `k`.

The XOR of a range is the bitwise XOR of every value in it. Both ranges are non-empty, since `i < j` and `j <= k`.

Return the number of such triples.

## Constraints

- `1 <= arr.length <= 300`
- `1 <= arr[i] <= 10^8`
