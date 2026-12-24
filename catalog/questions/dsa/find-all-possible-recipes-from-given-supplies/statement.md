A cook has a list of dishes. Each dish needs some items, and an item can be a dish too.

You are given:

- `recipes[i]`, the name of a dish.
- `ingredients[i]`, the items that dish needs.
- `supplies`, the items in the pantry. They never run out.

A dish can be made once every item it needs is available. An item is available when it is in the pantry, or when it is a dish that has already been made. A made dish never runs out either.

Return the names of all the dishes that can be made, in any order. If none can be made, return an empty list.

The picture shows the fourth example.

<figure data-figure="question"></figure>

Some dishes can never be made:

- a dish that needs an item which is neither in the pantry nor a dish that can be made
- dishes that need each other, or a dish that needs itself

## Constraints

- `n == recipes.length == ingredients.length`
- `1 <= n <= 100`
- `1 <= ingredients[i].length, supplies.length <= 100`
- `1 <= recipes[i].length, ingredients[i][j].length, supplies[k].length <= 10`
- Names use lowercase English letters only.
- The names in `recipes` and `supplies` together are all different.
- No item appears twice in the same `ingredients[i]`.
