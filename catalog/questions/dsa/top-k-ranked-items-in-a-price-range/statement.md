You are in a shop, given as a grid with `m` rows and `n` columns. Each cell holds one number:

- `0`: a wall. You cannot step onto it.
- `1`: an empty cell. You can walk through it.
- Above 1: an item, and the number is its price. You can walk through it too.

You begin at `start` = `[row, col]`, which is never a wall. One step moves you up, down, left or right to the next cell. Rows and columns count from 0.

Only items priced from `low` to `high` count, both ends included, where `pricing` = `[low, high]`. The start cell can be such an item.

An item's distance is the fewest steps from the start to it. Rank the items by these rules. Use the next rule only when the ones before it tie:

1. The smaller distance ranks higher.
2. The lower price ranks higher.
3. The smaller row number ranks higher.
4. The smaller column number ranks higher.

Return the positions of the `k` highest-ranked items you can reach, best first, each as `[row, col]`. If there are fewer than `k`, return all of them. If there are none, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m * n <= 10^5`, where `m` is the number of rows and `n` the number of columns
- `0 <= grid[i][j] <= 10^5`
- `pricing` is `[low, high]` with `2 <= low <= high <= 10^5`
- `start` is `[row, col]` with `0 <= row < m` and `0 <= col < n`, and `grid[row][col] > 0`
- `1 <= k <= m * n`
