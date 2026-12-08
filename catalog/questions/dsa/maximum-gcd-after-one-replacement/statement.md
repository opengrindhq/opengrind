You are given `T` test cases. Test case `t` has an array `A` of `N` integers and a bound `M`.

For each test case, you may replace at most one element of `A` with any integer `X` where `1 <= X <= M`. You may also leave the array as it is. Return the largest GCD the array can have after this choice. The GCD of an array is the largest integer that divides every element.

The input is two lists: `arrays`, holding each test case's array, and `bounds`, holding each test case's `M` in the same order. Return one answer per test case, in the same order.

## Constraints

- `1 <= T <= 10`, and `arrays` and `bounds` both have `T` entries
- `1 <= N <= 10^5` for each array, and the sum of `N` over all test cases is at most `10^5`
- `1 <= M <= 10^5` for each test case
- `1 <= A[i] <= 10^5`
