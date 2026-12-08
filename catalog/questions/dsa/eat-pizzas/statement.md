There are `n` pizzas in a row, and pizza `i` weighs `pizzas[i]`. You eat all of them over several days, exactly four pizzas per day. The number of pizzas is a multiple of four, so the last day finishes exactly.

On each day you choose any four pizzas that are still uneaten. Look at their weights from lightest to heaviest, as `w`, `x`, `y` and `z`. Your metabolism means you gain the weight of only one of the four:

- On an odd-numbered day (day 1, day 3, and so on) you gain `z`, the heaviest of the four.
- On an even-numbered day (day 2, day 4, and so on) you gain `y`, the second-heaviest of the four.

Return the largest total weight you can gain once every pizza has been eaten. Each pizza is eaten exactly once.

## Constraints

- `4 <= pizzas.length <= 2 * 10^5`
- `pizzas.length` is a multiple of 4.
- `1 <= pizzas[i] <= 10^5`
