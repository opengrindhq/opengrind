A phone directory keeps track of numbered extensions. There are `maxNumbers` of them, numbered from `0` to `maxNumbers - 1`, and all of them start out free.

Implement the class `PhoneDirectory`:

- `PhoneDirectory(maxNumbers)` creates the directory with every number free.
- `get()` takes the smallest free number, marks it as taken, and returns it. If every number is taken, it returns `-1`.
- `check(number)` returns true if the number is free and false if it is taken.
- `release(number)` marks the number as free again. Releasing a number that is already free changes nothing.

## Constraints

- `1 <= maxNumbers <= 10000`
- `0 <= number < maxNumbers`
- In total, there are at most 20000 calls to `get`, `check` and `release`.
