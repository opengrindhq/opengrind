You are given a 2D array `items` of length n, where `items[i] = [profit, category]`. Each item has a profit and a category label.

Choose a subsequence of exactly `k` items. The order of the items does not change the score.

The elegance of a chosen subsequence is its total profit plus the square of the number of distinct categories among the chosen items.

Return the largest elegance of any subsequence of exactly `k` items.

## Constraints

- `1 <= k <= items.length <= 10^5`
- `items[i].length == 2`
- `1 <= profit <= 10^9`
- `1 <= category <= items.length`
