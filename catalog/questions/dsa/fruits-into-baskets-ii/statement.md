You are given two lists of positive integers of the same length. `fruits[i]` is the quantity of the `i`-th fruit type, and `baskets[j]` is the capacity of the `j`-th basket. Quantities may repeat, and so may capacities.

Place the fruit types one at a time, from left to right. Each goes into the leftmost empty basket whose capacity is at least its quantity. A basket holds only one fruit type, even if there is room to spare. A fruit type with no such basket stays unplaced.

Return how many fruit types stay unplaced.

<figure data-figure="question"></figure>

## Constraints

- `1 <= fruits.length == baskets.length <= 100`
- `1 <= fruits[i], baskets[j] <= 1000`
