There are `n` cities, numbered from `0` to `n - 1`. Each city has at most one one-way road leaving it. City `i` has a road to city `edges[i]`. If `edges[i]` is `-1`, city `i` has no road out.

Roads can loop back, so a walk along them may return to a city it has already passed.

You are also given two cities, `node1` and `node2`. A city is a meeting point when both `node1` and `node2` can reach it by following roads. A city reaches itself in 0 roads. For each meeting point, take the longer of the two trips: the number of roads from `node1` to it, and the number of roads from `node2` to it.

Return the meeting point whose longer trip is the shortest. If two or more meeting points tie, return the one with the smallest number. If there is no meeting point at all, return `-1`.

## Constraints

- `2 <= edges.length <= 10^5`
- `-1 <= edges[i] < edges.length`
- `edges[i] != i`
- `0 <= node1, node2 < edges.length`
