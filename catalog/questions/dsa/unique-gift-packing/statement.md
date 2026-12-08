You are given `items`, a list where each element is the type label of one item. Count how many items there are of each type.

Choose a count for some of the types. A chosen type packs a count from 1 up to the number of items of that type. Counts of different chosen types must all be different, so no two chosen types can pack the same number. A type you skip packs nothing.

Return the largest total of all packed counts.

## Constraints

- `1 <= items.length <= 10^5`
- `0 <= items[i] <= 10^9`
