You are given a list of integers `values` and an integer `limit`. Positions in the list are numbered from 1.

Choose a subsequence, which means any set of positions kept in order. If you choose `k` of them, each chosen position `i` costs `i × k` plus the value at that position. So the same position costs more when you choose more positions. The score is the sum of the chosen costs.

<figure data-figure="question"></figure>

Return the largest `k` for which some choice of `k` positions scores at most `limit`. If even one position always scores more than `limit`, return 0.

## Constraints

- `1 <= values.length <= 10^5`
- `0 <= values[i] <= 10^4`
- `0 <= limit <= 10^9`
