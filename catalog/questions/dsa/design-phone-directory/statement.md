A phone directory hands out numbers from `0` to `maxNumbers - 1`. All of them start out free.

Implement the class `PhoneDirectory`:

- `PhoneDirectory(maxNumbers)` creates the directory with every number free.
- `get()` takes the smallest free number and returns it. If every number is taken, it returns `-1`.
- `check(number)` returns `true` if the number is free, and `false` if it is taken.
- `release(number)` makes the number free again. If it is already free, nothing changes. It returns nothing.

`release` can be called with a number that was never taken.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= maxNumbers <= 10000`
- `0 <= number < maxNumbers`
- At most `20000` calls in total are made to `get`, `check` and `release`.
