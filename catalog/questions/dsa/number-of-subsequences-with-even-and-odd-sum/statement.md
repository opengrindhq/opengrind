Given an array of `N` positive integers, count its non-empty subsequences in two groups: those whose sum is even, and those whose sum is odd.

A subsequence keeps the original order and is made by deleting zero or more elements. Two subsequences count as different when they use different positions, even if their values match.

Return a list of two integers: the number of subsequences with an even sum, then the number with an odd sum. Give both counts modulo 10^9+7.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
