A cook keeps a list of dishes. Each dish needs some items. An item is usually something in the pantry, or another dish that the cook can make first. An item can also be neither, and then no dish that needs it can be made.

You are given:

- `recipes[i]`, the name of a dish.
- `ingredients[i]`, the items that dish needs.
- `supplies`, the items in the pantry at the start. The pantry never runs out, so these items are always available.

A dish can be made once every item it needs is available. A dish made earlier can be one of those items. Two dishes may need each other, in which case neither can be made.

Return the names of all the dishes that can be made. The answer may be in any order.

## Constraints

- `n == recipes.length == ingredients.length`
- `1 <= n <= 100`
- `1 <= ingredients[i].length, supplies.length <= 100`
- `1 <= recipes[i].length, ingredients[i][j].length, supplies[k].length <= 10`
- Names use lowercase English letters only.
- The names in `recipes` and `supplies` together are all different.
- No item appears twice in the same `ingredients[i]`.
