There are `n` houses in a row, numbered 1 to `n`. A street joins each house to the next one. One extra street joins house `x` to house `y`. Either number can be the bigger one, and they can be the same house.

Every street takes one step to cross, and can be walked both ways. The distance between two houses is the fewest steps needed to walk from one to the other.

<figure data-figure="question"></figure>

For each `k` from 1 to `n`, count the ordered pairs of different houses `(a, b)` whose distance is exactly `k`. The pairs `(a, b)` and `(b, a)` count as two.

Return a list `answer` of length `n`, where `answer[k - 1]` is the count for `k` steps. It is 0 when no pair is that far apart.

## Constraints

- `2 <= n <= 100`
- `1 <= x, y <= n`
