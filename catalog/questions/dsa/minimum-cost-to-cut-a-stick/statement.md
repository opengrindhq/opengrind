A wooden stick is `n` units long and has a mark at every whole position from `0` to `n`. You are given `cuts`, a list of positions where the stick must be cut. Each position lies strictly between the two ends, and no position is listed twice.

You make every cut, one at a time, in any order you like. Cutting a piece costs its current length. The cut splits that piece into two pieces whose lengths add up to the length of the piece before the cut. A piece that has been split is never joined back.

Return the least total cost over all the orders you could use.

## Constraints

- `2 <= n <= 10^6`
- `1 <= cuts.length <= min(n - 1, 100)`
- `1 <= cuts[i] <= n - 1`
- All the values in `cuts` are distinct.
