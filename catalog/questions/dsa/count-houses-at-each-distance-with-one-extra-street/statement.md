There are `n` houses in a row, numbered from 1 to `n`. A street joins each house to the next one. One extra street joins house `x` and house `y`.

`x` can be larger than `y`. They can also be the same house, and then the extra street changes nothing.

The distance between two houses is the fewest streets you must walk to get from one to the other.

<figure data-figure="question"></figure>

For every distance `k` from 1 to `n`, count the ordered pairs `(house1, house2)` of different houses whose distance is exactly `k`. The pairs `(1, 2)` and `(2, 1)` count as two.

Return a list of length `n`. The item at index `k - 1` is the count for distance `k`.

## Constraints

- `2 <= n <= 10^5`
- `1 <= x <= n`
- `1 <= y <= n`
