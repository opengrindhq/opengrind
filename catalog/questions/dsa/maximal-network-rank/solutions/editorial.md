## Recount the roads for every pair

For every pair of different cities, scan the whole road list and count the roads that touch either city. Keep the largest count. This is correct, because it counts each road once no matter how many of the two cities it touches. It costs a full scan of the roads for each pair: about 2.5 × 10⁷ steps when there are 100 cities and the most roads.

## Count each city's roads, then try every pair

Build two things from the roads. The first is a count of roads at each city: a road `[a, b]` adds one to `a` and one to `b`. The second is a set of the joined pairs, stored with the smaller city first.

For a pair `x` and `y`, the roads touching either city are the roads at `x` plus the roads at `y`, minus the one road joining them if there is one. So the rank is the two counts, minus one when the pair is joined. Try every pair of different cities and keep the largest rank.

The count pass reads each road once. There are about n² / 2 pairs, and each one is a constant amount of work, so the total is O(n² + E) time, where E is the number of roads. The space is O(n + E): one count per city and one set entry per road.

Walk through the first example, `n = 5` with roads `[0, 2], [1, 2], [2, 4], [3, 4]`. The counts are 1 for city 0, 1 for city 1, 3 for city 2, 1 for city 3, and 2 for city 4.

| Pair | Counts | Joined? | Rank |
|---|---|---|---|
| 2 and 4 | 3 + 2 | yes | 4 |
| 2 and 0 | 3 + 1 | yes | 3 |
| 2 and 3 | 3 + 1 | no | 4 |
| 2 and 1 | 3 + 1 | yes | 3 |
| 0 and 4 | 1 + 2 | no | 3 |

The largest rank is 4.
