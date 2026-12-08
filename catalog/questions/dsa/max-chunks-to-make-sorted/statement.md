You are given a list `arr` that holds each whole number from 0 to n - 1 exactly once, in some order.

Cut the list into pieces, one after another, so that every value lands in exactly one piece. Sort each piece on its own, then join the sorted pieces back together in order. The joined result must be the values 0, 1, ..., n - 1 in increasing order.

Return the largest number of pieces you can cut the list into.

## Constraints

- `n == arr.length`
- `1 <= n <= 10`
- `0 <= arr[i] < n`
- All the values in `arr` are different.
