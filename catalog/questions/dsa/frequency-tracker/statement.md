Design a structure that holds a collection of integers, where the same value may appear many times, and that answers questions about how often each value appears.

Implement the `FrequencyTracker` class:

- `FrequencyTracker()` starts with an empty collection.
- `add(number)` puts one more copy of `number` into the collection.
- `delete_one(number)` removes one copy of `number`. If no copy of `number` is in the collection, nothing changes.
- `has_frequency(frequency)` returns `true` if some value appears in the collection exactly `frequency` times, and `false` otherwise.

## Constraints

- `1 <= number <= 10^5`
- `1 <= frequency <= 10^5`
- At most `2 * 10^5` calls are made to `add`, `delete_one` and `has_frequency` in total.
