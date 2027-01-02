You are given an array `values` of `N` integers.

Pick two integers `X` and `Y` with `X <= Y` to make an interval `[X, Y]`. They can be any integers, including ones that are not in the array.

The interval gets a score, which starts at 0. Each value from `X` to `Y`, both ends included, adds 1. Every other value subtracts 1. A value that appears more than once counts each time.

The picture shows the fourth example with one possible interval as a band.

<figure data-figure="question"></figure>

Return two numbers: the largest score that any interval can give, then the smallest.

## Constraints

- `1 <= N <= 100000`
- `-10^9 <= values[i] <= 10^9`
