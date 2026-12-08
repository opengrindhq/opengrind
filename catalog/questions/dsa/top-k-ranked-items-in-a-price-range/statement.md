You get a shop floor as a grid with `m` rows and `n` columns. Each cell holds one of these:

- `0`: a wall. You cannot step onto it.
- `1`: an empty cell you can walk through.
- A number above 1: an item, and that number is its price. You can walk through item cells too.

One step moves you to one of the four cells next to you (up, down, left or right). You start at `start` = `[row, col]`, and that cell is never a wall. Rows and columns count from 0.

You only care about items priced inside `pricing` = `[low, high]`, both ends included. The distance of an item is the fewest steps from the start to it. Items are ranked by these rules, applied in order until one of them tells two items apart:

1. A smaller distance ranks higher.
2. A lower price ranks higher.
3. A smaller row number ranks higher.
4. A smaller column number ranks higher.

Return the positions of the `k` highest-ranked items in the price range, best first, each as `[row, col]`. If fewer than `k` such items can be reached, return all of them.

## Constraints

- `1 <= m * n <= 10^5`, where `m` is the number of rows and `n` the number of columns
- `0 <= grid[i][j] <= 10^5`
- `pricing` is `[low, high]` with `2 <= low <= high <= 10^5`
- `start` is `[row, col]` with `0 <= row < m` and `0 <= col < n`, and `grid[row][col] > 0`
- `1 <= k <= m * n`
