Bags stand in a line, one at every whole number from 1 upward. You get a list of stretches that says where the coins are. Each stretch is `[start, end, count]`: every bag from `start` to `end`, both included, holds `count` coins. Stretches never share a bag, and they can come in any order. A bag outside every stretch is empty.

Choose a run of `k` bags that stand next to each other. Return the most coins one such run can hold.

The picture shows the last example, with one column for each bag.

<figure data-figure="question"></figure>

## Constraints

- `1 <= coins.length <= 10^5`
- `1 <= k <= 10^9`
- Each stretch is `[start, end, count]` with `1 <= start <= end <= 10^9` and `1 <= count <= 1000`.
- No two stretches share a bag.
