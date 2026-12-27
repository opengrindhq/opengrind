A row holds `n` piles of stones. Pile `i` holds `stones[i]` stones.

One move takes exactly `k` neighbouring piles and merges them into one pile, which stays in their place in the row. The move costs the total number of stones in those `k` piles.

<figure data-figure="question"></figure>

Return the least total cost of merging the whole row into one pile. If that cannot be done, return -1. A row that starts with one pile costs 0.

## Constraints

- `1 <= n <= 30`, where `n` is the length of `stones`
- `1 <= stones[i] <= 100`
- `2 <= k <= 30`, so `k` can be larger than `n`
