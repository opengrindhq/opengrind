You have a bag and a list of item types. Item type `i` is worth `values[i]` and weighs `weights[i]`. You may take any number of copies of each type, including none.

Choose copies so that their total weight is at most `capacity`. The bag doesn't have to be full. Return the largest total value you can reach. If no item fits, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(values) == len(weights) <= 500`
- `1 <= capacity <= 1000`
- `1 <= weights[i] <= 500`
- `1 <= values[i] <= 500`
- Two item types may have the same value, the same weight, or both.
