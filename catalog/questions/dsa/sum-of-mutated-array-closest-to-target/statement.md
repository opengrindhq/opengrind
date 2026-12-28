You get a list `arr` of positive whole numbers and a whole number `target`.

Choose a whole number `value`, 0 or more. Every number in `arr` that is larger than `value` is replaced by `value`. The other numbers stay as they are.

Return the `value` that makes the new total closest to `target`. If two values are equally close, return the smaller one.

`value` doesn't have to be a number in `arr`, and the new total can be below or above `target`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^4`
- `1 <= arr[i], target <= 10^5`
