You have a list of fruit types, where each entry is the quantity of that type, and a list of baskets, where each entry is a capacity. A basket holds at most one fruit type, and a fruit type needs a basket with at least its quantity of room.

Process the fruit types from left to right. Each one goes into the leftmost basket that is still empty and has a capacity of at least its quantity. A fruit type with no such basket stays unplaced.

Return the number of fruit types that stay unplaced.

## Constraints

- `1 <= fruits.length == baskets.length <= 100`
- `1 <= fruits[i], baskets[i] <= 1000`
