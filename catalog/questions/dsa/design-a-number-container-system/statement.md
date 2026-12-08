Design a container system that holds one number at each index, and answers where a number can be found.

Implement the class `NumberContainers`:

- `NumberContainers()` creates an empty system.
- `change(index, number)` stores `number` at `index`. If that index already holds a number, the old number is replaced.
- `find(number)` returns the smallest index that currently holds `number`, or `-1` if no index holds it.

An index that was never filled holds nothing. Each index holds at most one number at a time.

## Constraints

- `1 <= index, number <= 10^9`
- At most `10^5` calls in total will be made to `change` and `find`.
