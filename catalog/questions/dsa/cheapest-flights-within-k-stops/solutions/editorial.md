## Try every route with at most k stops

Walk every route from the start that never returns to a city and uses at most k plus one flights. Keep the cheapest route that reaches the destination.

A trip with k stops has k plus one flights, so the walk stops after that many. A route that loops back to a city can only cost more, so skipping revisits loses nothing. This is correct. But the number of routes grows very fast with the number of cities and the limit, so on a dense network with 100 cities it is far too slow.

## Relax every flight in k plus one rounds

Keep the cheapest known cost to each city, starting with 0 for the start and infinity for the rest. Then repeat k plus one times. In each round, copy the costs first. For every flight from `a` to `b`, check whether the copied cost to `a` plus the price beats the current cost to `b`, and if so, take it.

The copy is the key step. After round `j`, each cost is the cheapest trip using at most `j` flights. A round can add only one flight to a trip, so the stop limit holds.

Take the example `n = 4`, flights `0→1 (7)`, `1→2 (7)`, `2→3 (7)`, `0→2 (30)`, with `k = 2`. That gives three rounds. Costs start as `[0, ∞, ∞, ∞]`.

| Round | Costs after the round |
|---|---|
| 1 | `[0, 7, 30, ∞]` |
| 2 | `[0, 7, 14, 37]` |
| 3 | `[0, 7, 14, 21]` |

In round 2, the flight `2→3` reads the copied cost to city 2, which is 30, so it gives 37. In round 3 it reads 14, which gives 21. The answer is 21.

This is O(k · E) time, where E is the number of flights. That is at most about 5 × 10⁵ steps here. It uses O(n) space.
