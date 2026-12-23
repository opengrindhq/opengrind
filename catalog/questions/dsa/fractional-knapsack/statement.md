You have `n` items and a knapsack. Item `i` is worth `values[i]` and weighs `weights[i]`. The knapsack holds a total weight of at most `capacity`.

You may cut an item and pack only part of it. The part has the same share of the item's value as it has of its weight: half the weight of an item brings half its value. Each item can be used once, whole or in part.

Return the largest total value the knapsack can hold, rounded to 6 decimal places.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n = values.length = weights.length <= 10^5`
- `1 <= capacity <= 10^9`
- `1 <= values[i] <= 10000`
- `1 <= weights[i] <= 10000`
- All values, weights and the capacity are integers.
