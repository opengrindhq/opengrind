Build a container of whole numbers that supports three operations: add a number, check whether a number is present, and remove one copy of a number. A number may be added more than once, and each copy is kept separately.

Implement the class `Skiplist`:

- The constructor takes no arguments and starts with no values.
- `search(target)` returns `true` if at least one copy of `target` is present, and `false` otherwise.
- `add(num)` adds one copy of `num`. It returns nothing.
- `erase(num)` removes one copy of `num` and returns `true`. If `num` is not present, it changes nothing and returns `false`.

Do not use a ready-made sorted container, set or tree from a library. Each operation should take O(log n) time on average, where n is the number of values stored.

The picture below shows the calls of the first example, each with its arguments in brackets.

<figure data-figure="question"></figure>

## Constraints

- `0 <= num, target <= 2 * 10^4`
- At most `5 * 10^4` calls will be made to `search`, `add` and `erase`.
