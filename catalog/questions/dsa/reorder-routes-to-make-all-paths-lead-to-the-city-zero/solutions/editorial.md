## Ask which side the capital is on, for each road

Take one road out of the map. The map splits into two parts, and city 0 lies in one of them. The road points away from the capital exactly when its start city is on the capital's side. So for each road, check whether city 0 can still reach the road's start once that road is removed. If it can, count the road.

This is correct, but each road needs its own search of the map. With 50,000 cities that is far too many steps. It is O(n^2) time and O(n) space.

## Walk outward from the capital

Treat every road as usable in both directions, and walk outward from city 0. Each city is reached once, along one road. When the walk crosses a road in that road's own direction, the road points away from the capital, so it costs one reversal. When the walk crosses a road against its direction, the road already points toward the capital, so it costs nothing. The total cost is the answer.

On the first example, `n = 4` and `connections = [[0, 2], [3, 2], [1, 3]]`:

| Walk step | Road crossed | Crossed in its direction? | Cost | Total |
|---|---|---|---|---|
| 0 to 2 | `[0, 2]` | yes | 1 | 1 |
| 2 to 3 | `[3, 2]` | no | 0 | 1 |
| 3 to 1 | `[1, 3]` | no | 0 | 1 |

The answer is 1. Each city is visited once and each road is looked at twice, so this is O(n) time and O(n) space.
