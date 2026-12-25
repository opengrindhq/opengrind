You are given a list of `n` positive integers, `arr`, in any order. Some values may repeat.

A choice is any set of positions in the list, and it may be empty. A choice is valid when no two of its positions hold the same value. The empty choice is always valid.

Two choices are different when they pick different positions, even if the values at those positions match.

Return the number of valid choices, modulo 1,000,000,007.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `1 <= arr[i] <= 10^5`
