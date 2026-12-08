A row holds `n` piles of stones. Pile `i` holds `stones[i]` stones.

One move takes exactly `k` neighbouring piles, standing next to each other in the row, and merges them into a single pile. The cost of the move is the total number of stones in those `k` piles.

Return the least total cost of merging all the piles into one pile. If that cannot be done, return -1.

## Constraints

- `1 <= n <= 30`, where `n` is the length of `stones`
- `1 <= stones[i] <= 100`
- `2 <= k <= 30`
