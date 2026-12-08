The number line has a bag on every whole number from 1 upward. Some of the bags hold coins. You get a list of stretches. Each stretch is `[start, end, count]`: every bag from `start` to `end` (both included) holds `count` coins. Stretches never share a bag, but they can come in any order in the list.

Choose a run of `k` bags that sit next to each other. Return the most coins that one such run can hold.

## Constraints

- `1 <= coins.length <= 10^5`
- `1 <= k <= 10^9`
- Each stretch is `[start, end, count]` with `1 <= start <= end <= 10^9` and `1 <= count <= 1000`.
- No two stretches share a bag.
