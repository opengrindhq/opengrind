Two baskets each hold `n` fruits. `basket1` and `basket2` list what each fruit costs.

In one swap, you choose one fruit from each basket and exchange them. The swap costs the smaller of their two costs. You may make as many swaps as you like, or none.

The baskets are equal when they hold the same costs, each the same number of times. Order doesn't matter.

<figure data-figure="question"></figure>

Return the least total cost that makes the two baskets equal, or `-1` if it can't be done.

## Constraints

- `basket1.length == basket2.length`
- `1 <= basket1.length <= 10^5`
- `1 <= basket1[i], basket2[i] <= 10^9`
