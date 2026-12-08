Build a container of whole numbers that keeps its values in sorted order. It supports three operations: add a number, check whether a number is present, and remove one copy of a number. A number may be added more than once, and each copy is kept separately.

Implement the class `Skiplist` with these methods:

- The constructor starts with no values.
- `search(target)` returns `true` if `target` is present, and `false` otherwise.
- `add(num)` adds one copy of `num`.
- `erase(num)` removes one copy of `num` and returns `true`. If `num` is not present, nothing changes and it returns `false`. If there are several copies, it does not matter which one is removed.

Do not use a ready-made sorted container, set or tree from a library. Each operation should take logarithmic time on average, where n is the number of values stored.

## Constraints

- `0 <= num, target <= 2 * 10^4`
- At most `5 * 10^4` calls will be made to `search`, `add` and `erase`.
