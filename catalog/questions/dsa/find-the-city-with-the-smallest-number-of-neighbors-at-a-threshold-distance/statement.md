There are `n` cities, labelled `0` to `n - 1`. Some pairs are joined by a two-way road: `edges[i] = [from, to, weight]` is a road between cities `from` and `to`, and `weight` is its length.

A trip follows one or more roads, and its length is the sum of theirs. Two different cities are close when the shortest trip between them is at most `distance_threshold` long. If no trip joins them, they are not close.

<figure data-figure="question"></figure>

Return the city with the fewest close cities. If several cities tie, return the one with the largest label.

## Constraints

- `2 <= n <= 100`
- `1 <= edges.length <= n * (n - 1) / 2`
- `edges[i].length == 3`
- `0 <= from < to < n`
- `1 <= weight, distance_threshold <= 10^4`
- Each pair `(from, to)` appears at most once.
