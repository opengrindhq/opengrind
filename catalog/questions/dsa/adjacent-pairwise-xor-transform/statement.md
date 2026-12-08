You are given an array `arr` of `N` positive integers. Build a new array of the same length. For each position `i` before the last one, the new value is `arr[i]` XOR `arr[i + 1]`, where both values are taken from the original array. The last position keeps its own value. Return the new array.

XOR means the bitwise exclusive or of two integers.

## Constraints

- `1 <= N <= 10^5`
- `1 <= arr[i] <= 10^9`
