## Walk from every position

Each starting position `k` gives a set: follow the values from `k` until one would repeat. Write out the set for every `k` and keep the largest. Each walk takes up to `n` steps, and there are `n` starting positions, so this is O(n²) time and O(n) space for the set. At 100,000 values it is far too slow.

## Follow each chain once

Every position has exactly one next position, so the walks never merge. A walk can only come back to where it started. That means each chain needs measuring only once.

Keep a mark on each position and go through the positions in order. A marked position was already measured by an earlier walk, so skip it. Otherwise walk from it, marking each position you pass and counting them. When the walk reaches a marked position, it has come back to its own start, and the count is that chain's size. Keep the largest count.

On the first example, `nums = [1, 2, 0, 4, 5, 3, 6]`:

| Start | Positions walked | Size | Largest so far |
|---|---|---|---|
| 0 | 0, 1, 2 (then 0 is marked) | 3 | 3 |
| 1, 2 | already marked, skip | | 3 |
| 3 | 3, 4, 5 (then 3 is marked) | 3 | 3 |
| 6 | 6 (then 6 is marked) | 1 | 3 |

Each position is marked and passed exactly once, so this is O(n) time and O(n) space for the marks.
