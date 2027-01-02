There are `n` pizzas, and pizza `i` weighs `pizzas[i]`. You eat all of them over several days, exactly four a day. Each pizza is eaten once, and `n` is a multiple of four.

Each day you choose any four pizzas that are still uneaten. Call their weights `w`, `x`, `y` and `z`, from lightest to heaviest. You gain the weight of only one of them:

- On an odd-numbered day (day 1, day 3, and so on) you gain `z`, the heaviest.
- On an even-numbered day (day 2, day 4, and so on) you gain `y`, the second-heaviest.

<figure data-figure="question"></figure>

Weights can repeat. When the two heaviest are equal, `y` and `z` are the same weight.

Return the largest total weight you can gain once every pizza has been eaten.

## Constraints

- `4 <= pizzas.length <= 2 * 10^5`
- `pizzas.length` is a multiple of 4.
- `1 <= pizzas[i] <= 10^5`
