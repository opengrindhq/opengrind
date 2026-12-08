## Walk to each city

Try each city in turn. For it, walk from `node1` along the roads until you reach it or run out of roads, and do the same from `node2`. If both walks reach the city, its longer trip is the larger of the two counts. Keep the best city seen so far. Each walk can take up to n steps and there are n cities, so this is O(n²) time and O(1) extra space. It is correct, but too slow for 100,000 cities.

## Walk both, then scan

Every city has at most one road out. So from `node1` there is exactly one path, and the same holds for `node2`. Walk each path once and record, for each city on it, how many roads the walk took. A walk that reaches a city it has already passed has gone round a loop, so it stops there.

Now scan the cities in order. A city both starts reach has a longer trip, and the smallest longer trip wins. Using a strict "less than" in the scan keeps the smallest number when two cities tie.

Walkthrough on example 2: `edges = [1, 2, 0]`, `node1 = 0`, `node2 = 1`.

| City | Trip from 0 | Trip from 1 | Longer trip |
|---|---|---|---|
| 0 | 0 | 2 | 2 |
| 1 | 1 | 0 | 1 |
| 2 | 2 | 1 | 2 |

City 1 has the smallest longer trip, so the answer is 1. Taking the first shared city on the walk from `node1` would have given 0, which is not the best.

Complexity: O(n) time, and O(n) space for the two trip lists.
