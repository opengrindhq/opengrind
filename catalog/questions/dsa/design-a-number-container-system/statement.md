Design a system that holds one number at each index, and can say where a number is.

Implement the class `NumberContainers`:

- `NumberContainers()` creates an empty system. No index holds a number yet.
- `change(index, number)` puts `number` at `index`. If the index already holds a number, the new one replaces it.
- `find(number)` returns the smallest index that holds `number` now, or `-1` if no index does.

Several indices can hold the same number. Indices can be filled in any order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= index, number <= 10^9`
- At most `10^5` calls in total are made to `change` and `find`.
