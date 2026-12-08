There are `n` houses in a row, numbered from 1 to `n`. House `i` has a street to house `i + 1` for every `1 <= i <= n - 1`. There is one extra street joining house `x` and house `y`. The two can be the same house, in which case the extra street joins a house to itself and changes nothing.

The distance between two houses is the fewest streets you must walk to get from one to the other.

For every distance `k` from 1 to `n`, count the ordered pairs `(house1, house2)` of different houses whose distance is exactly `k`. The pair `(1, 2)` and the pair `(2, 1)` count as two separate pairs.

Return a list of length `n`. The element at index `k - 1` is the number of ordered pairs at distance `k`.

## Constraints

- `2 <= n <= 10^5`
- `1 <= x <= n`
- `1 <= y <= n`
