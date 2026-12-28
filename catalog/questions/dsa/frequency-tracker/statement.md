Design a collection of integers that can say whether some value in it appears an exact number of times. The same value can be in the collection more than once.

Implement the `FrequencyTracker` class:

- `FrequencyTracker()` starts with an empty collection.
- `add(number)` puts one more copy of `number` in the collection.
- `delete_one(number)` takes one copy of `number` out. If there is none, nothing changes.
- `has_frequency(frequency)` returns `true` if at least one value appears exactly `frequency` times, and `false` otherwise.

The picture below shows the calls of the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number <= 10^5`
- `1 <= frequency <= 10^5`
- At most `2 * 10^5` calls are made to `add`, `delete_one` and `has_frequency` in total.
