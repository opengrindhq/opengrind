There are `n` cities, numbered from `0` to `n - 1`. Each city has at most one road leaving it, and roads are one-way. City `i` has a road to city `edges[i]`. If `edges[i]` is `-1`, city `i` has no road out. Roads may form loops.

Two of the cities, `node1` and `node2`, are starting points. They may be the same city. A trip from a start to a city is the number of roads followed to get there. A start reaches itself in 0 roads.

A **meeting point** is a city that both starts can reach. It has two trips, one from each start. Its cost is the longer of the two.

Return the meeting point with the smallest cost. If several tie, return the one with the smallest number. If there is no meeting point, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= edges.length <= 10^5`
- `-1 <= edges[i] < edges.length`
- `edges[i] != i`
- `0 <= node1, node2 < edges.length`
