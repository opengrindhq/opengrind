You are given an array `values` of `N` integers, where `N` is its length.

Pick two integers `X` and `Y` with `X <= Y` to make an interval `[X, Y]`. They can be any integers, including ones that are not in the array.

Start a score at 0 and go through the array once. A value inside the interval adds 1 to the score. A value outside the interval subtracts 1.

Return two numbers: the largest final score that any interval can give, then the smallest.

## Constraints

- `1 <= N <= 100000`
- `-10^9 <= values[i] <= 10^9`
