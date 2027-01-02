You are given `T` test cases. Each one has an array `A` of `N` positive integers and a bound `M`.

In each test case, you may replace at most one element of `A` with any integer from `1` to `M`. You may also leave the array as it is. Return the largest GCD the array can have.

The GCD of an array is the largest integer that divides every element. The GCD of an array with one element is that element.

The input is two lists. `arrays` holds the array of each test case, and `bounds` holds each `M` in the same order. Return a list with one answer per test case, in that order.

<figure data-figure="question"></figure>

The picture shows the first example, with `A = [8, 12, 5, 20]` and `M = 6`.

## Constraints

- `1 <= T <= 10`, and `arrays` and `bounds` both have `T` entries
- `1 <= N <= 10^5` for each array, and the sum of `N` over all test cases is at most `10^5`
- `1 <= M <= 10^5` for each test case
- `1 <= A[i] <= 10^5`
