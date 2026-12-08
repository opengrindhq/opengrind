You are given a list of `n` integers. Some values may repeat.

A choice is any set of positions in the list. The empty choice counts, and so does the choice of every position. A choice is valid when no two of its positions hold the same value. Two choices are different when they pick different positions, even if the values at those positions match.

Return the number of valid choices, modulo 1,000,000,007.

## Constraints

- `1 <= n <= 10^5`
- `1 <= arr[i] <= 10^5`
