Design a data structure that stores integers and says whether two of them add up to a given value.

Implement the `TwoSum` class:

- `TwoSum()` creates an object with nothing stored yet.
- `add(number)` stores `number`. It returns nothing.
- `find(value)` returns `true` if two different stored entries add up to `value`, and `false` otherwise.

Each call to `add` stores one new entry, even if the same number is already stored. So a number can be paired with itself only if it was added at least twice.

<figure data-figure="question"></figure>

## Constraints

- `-10^5 <= number <= 10^5`
- `-2^31 <= value <= 2^31 - 1`
- At most `10^4` calls are made to `add` and `find` in total.
