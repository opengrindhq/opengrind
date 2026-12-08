You walk along a row of fruit trees, from left to right. Tree `i` produces fruit of kind `fruits[i]`.

You have two baskets. Each basket holds one kind of fruit, with no limit on how much. Pick a tree to start from. From there, moving right, you pick exactly one fruit from every tree you pass, starting with the tree you chose. Every fruit you pick must fit in a basket. Stop at the first tree whose fruit does not fit, or at the end of the row.

Return the most fruit you can pick in one walk.

## Constraints

- `1 <= fruits.length <= 10^5`
- `0 <= fruits[i] < fruits.length`
