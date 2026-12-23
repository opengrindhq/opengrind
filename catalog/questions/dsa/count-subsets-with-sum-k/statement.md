You are given a list `arr` of positive integers and an integer `k`. A subset is any choice of positions in `arr`, each used at most once.

Return how many subsets have values that add up to exactly `k`. If none does, return `0`.

<figure data-figure="question"></figure>

Values can repeat. Equal values at different positions give different subsets.

The count can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= len(arr) <= 100`
- `1 <= arr[i] <= 1000`
- `1 <= k <= 1000`
