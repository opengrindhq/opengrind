## Relax every road again and again

Keep the best known hours to every town, starting with 0 for town 1 and no value for the rest. Go through every road in both directions. If going along a road gives the town at its far end fewer hours, record the new value and the town it came from. Repeat this `n - 1` times.

This is correct, because a route through `n` towns uses at most `n - 1` roads, and each pass fixes at least one more road of the route. But each pass sweeps every road, so the total is O(n * m) time and O(n + m) space. With 10,000 towns and 20,000 roads that is hundreds of millions of steps, which is far too slow.

## Settle the nearest town with a heap

The same idea, but the heap finds the nearest unsettled town. Push `(0, 1)`. Pop the smallest entry. If its hours are larger than the best known value for that town, it is out of date, so skip it. Otherwise relax its roads, and push each town whose best value improved.

Take the first example, `n = 5`. Town 1 is popped at 0 hours. Its roads reach town 2 (2 hours) and town 4 (1 hour). Town 4 is popped next. Its road to town 3 gives 3 hours. Town 3 is popped, and its road to town 5 gives 4 hours. Town 5 is reached at 4 hours by the route 1, 4, 3, 5, and the road 1, 2, 5 at 7 hours never beats it.

Each road is looked at at most twice, and each push or pop costs O(log m). So the time is O((n + m) log m), and the space is O(n + m) for the graph, the heap and the parent links. The parent link is what lets the route be walked back from town `n` to town 1.
