You are given a positive integer `modulus` and a list `values` of N integers. Every value is between 0 and `modulus - 1`.

In one operation you pick any group of positions. The group may be empty or hold every position. Each picked value goes up by 1, and a value of `modulus - 1` goes up to 0. All picked positions move together in that one operation.

Return the fewest operations needed to make the list non-decreasing, so that each value is at least the value before it.

## Constraints

- `1 <= N <= 10^5`
- `1 <= modulus <= 10^5`
- `0 <= values[i] < modulus`
