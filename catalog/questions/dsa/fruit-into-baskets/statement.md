A row of fruit trees runs from left to right. Tree `i` gives fruit of kind `fruits[i]`. Kinds are numbers, and many trees may give the same kind.

You have two baskets. Each basket holds one kind of fruit, as much of it as you like.

Start at any tree and walk right. Pick exactly one fruit from every tree, the first one included, without skipping any. Stop at the first tree whose fruit fits neither basket, or at the end of the row.

Return the most fruit you can pick in one walk.

<figure data-figure="question"></figure>

## Constraints

- `1 <= fruits.length <= 10^5`
- `0 <= fruits[i] < fruits.length`
