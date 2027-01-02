You are given a list `items`. Each item is a pair `[profit, category]`, and several items may share a category.

Choose a subsequence of exactly `k` items. Order doesn't matter here, so any `k` of the items will do.

The elegance of the chosen items is their total profit plus the square of the number of distinct categories among them.

The picture below shows the second example.

<figure data-figure="question"></figure>

Return the largest elegance of any `k` items. It can be too large for 32 bits.

## Constraints

- `1 <= k <= items.length <= 10^5`
- `items[i].length == 2`
- `1 <= profit <= 10^9`
- `1 <= category <= items.length`
