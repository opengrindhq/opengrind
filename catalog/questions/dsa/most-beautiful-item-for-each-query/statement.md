A shop stocks some items. Item `i` is a pair `[price_i, beauty_i]`.

You are given a list of budgets in `queries`. For each budget, find the highest beauty among the items whose price does not go over that budget. If no item fits the budget, the answer for that budget is 0.

Return the answers in the same order as `queries`.

## Constraints

- `1 <= items.length, queries.length <= 10^5`
- `items[i].length == 2`
- `1 <= price_i, beauty_i, queries[j] <= 10^9`
