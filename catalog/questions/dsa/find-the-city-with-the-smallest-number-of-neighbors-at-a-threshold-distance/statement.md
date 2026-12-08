The map has `n` cities, labelled `0` through `n - 1`. Some pairs of cities are joined by a two-way road. `edges[i] = [from, to, weight]` describes one road and its length. `distance_threshold` is the largest distance that still counts as close.

Two cities are close when the shortest route between them, which may pass through other cities, has length at most `distance_threshold`. If there is no route at all, the cities are not close. A city is never close to itself.

Return the city with the fewest close cities. If several cities tie for the fewest, return the largest of their labels.

## Constraints

- `2 <= n <= 100`
- `1 <= edges.length <= n * (n - 1) / 2`
- `edges[i].length == 3`
- `0 <= from < to < n`
- `1 <= weight, distance_threshold <= 10^4`
- Every pair `(from, to)` appears at most once.
