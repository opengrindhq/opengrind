You are given two arrays `a` of length `n` and `b` of length `m`. Every value is a positive integer.

One move: pick any contiguous block of one array and replace it with a single element equal to the sum of that block. You may make moves on either array, as many times as you like, in any order.

Return the largest length the two arrays can have while being equal after some moves. Return -1 if no sequence of moves makes them equal.

A subarray is a contiguous part of an array. An array may end up with a single element.

## Constraints

- `1 <= n, m <= 10^5`
- `1 <= a[i], b[j] <= 10^4`
