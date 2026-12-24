A set starts out holding every positive integer: 1, 2, 3, and so on without end.

Implement the class `SmallestInfiniteSet`:

- `SmallestInfiniteSet()` starts with every positive integer in the set.
- `pop_smallest()` removes the smallest integer in the set and returns it.
- `add_back(num)` puts `num` back into the set. If `num` is already in the set, nothing changes. It returns nothing.

`add_back` can be called with a number that was never removed.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num <= 1000`
- At most `1000` calls in total are made to `pop_smallest` and `add_back`.
