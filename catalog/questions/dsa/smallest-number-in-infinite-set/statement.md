Keep a set that starts out holding every positive integer: 1, 2, 3, and so on without end. Implement the class `SmallestInfiniteSet` with these methods:

- `SmallestInfiniteSet()` starts with every positive integer in the set.
- `pop_smallest()` removes the smallest integer still in the set, and returns it.
- `add_back(num)` puts `num` into the set. If `num` is already in the set, nothing changes.

## Constraints

- `1 <= num <= 1000`
- At most `1000` calls in total are made to `pop_smallest` and `add_back`.
