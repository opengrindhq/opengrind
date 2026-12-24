A row has `n` seats numbered from `0` to `n - 1`. In the list `seats`, a `1` means the seat is taken by a person and a `0` means it is empty.

<figure data-figure="question"></figure>

You want an empty seat as far as possible from the nearest person. The distance between two seats is the difference of their numbers.

For the best choice of empty seat, return its distance to the nearest person.

## Constraints

- `2 <= seats.length <= 2 * 10^4`
- `seats[i]` is `0` or `1`.
- At least one seat is empty, and at least one is taken.
