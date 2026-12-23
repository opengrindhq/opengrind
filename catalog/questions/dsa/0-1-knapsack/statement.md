You have `n` items and a bag. Item `i` is worth `values[i]` and weighs `weights[i]`. The bag holds a total weight of at most `capacity`.

Choose items to put in the bag so that their total value is as large as possible. You take an item whole or leave it out, and you can take each item at most once. Return the largest total value. If no item fits, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 500`
- `values` and `weights` both have length `n`
- `1 <= capacity <= 1000`
- `1 <= weights[i] <= 500`
- `1 <= values[i] <= 500`
