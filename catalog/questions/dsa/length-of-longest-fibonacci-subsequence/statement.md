You are given a strictly increasing list `arr` of positive integers. A list of values is Fibonacci-like when it has at least three values, and each value after the first two is the sum of the two values just before it.

A subsequence of `arr` keeps the original order, and it may skip any number of values, including none. Return the length of the longest subsequence of `arr` that is Fibonacci-like. If there is none, return 0.

## Constraints

- `3 <= arr.length <= 1000`
- `1 <= arr[i] < arr[i + 1] <= 10^9`
