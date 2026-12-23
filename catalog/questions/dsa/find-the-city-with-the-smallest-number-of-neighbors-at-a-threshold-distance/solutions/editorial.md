## Search from one city at a time

The roads don't tell you which cities are close. Two cities with no road between them may be close through a third. A road may also be longer than a trip that goes round it. So we need shortest trips, not roads.

The plain way is to search from each city in turn. Start with `0` for that city and infinity for the rest. Then go over the list of roads. If the way to one end plus the road is shorter than what the other end has, store the shorter length. This is called relaxing a road.

A shortest trip never visits a city twice, so it has at most `n - 1` roads. Going over the list `n - 1` times finds them all. This search is called Bellman-Ford.

The picture below runs it on the first example. Each step is one whole search, which adds one row to the table and counts the close cities.

<figure data-figure="city-by-city"></figure>

It is correct, but every search starts from nothing. With `m` roads, that is O(n² × m) time. At 100 cities with every road present, it checks about 49 million roads. It keeps one list of distances, so the space is O(n).

## Let each city be a stop, in turn

The searches repeat each other's work. The way from city 0 to city 3 is measured again inside every longer trip that uses it. If we keep every pair in one table, a longer trip can reuse the shorter ones.

So start `dist[i][j]` with the road lengths, filled in both ways. A city to itself is `0`, and a pair with no road is infinity. Then allow stops, one city at a time. When city `k` is allowed, a trip through it is a way to `k` plus a way on from `k`. Both are already in the table. Each pair needs one check: is `dist[i][k] + dist[k][j]` shorter than `dist[i][j]`?

The picture below fills the table. Watch city 1 to city 3: that trip has two stops, yet it takes one sum.

<figure data-figure="turns"></figure>

This is the Floyd-Warshall algorithm. Now the question is only a count. The next picture reads the finished table one row at a time.

<figure data-figure="count-close"></figure>

### Why nothing is missed

Take the shortest trip for any pair, and look at the last of its stops to get a turn. By then, the parts on each side of it are in the table. That turn adds them up.

This only works if the stop is the outermost loop. Suppose you pick a pair first and try every stop for it. That pair may be settled before its parts are known. The test `stop-order` catches this.

### Two rules that are easy to miss

- **Use the shortest trip, not the road.** On the first example, counting roads alone gives city 1. The answer is 3.
- **On a tie, the largest label wins.** Cities are counted in order, so compare with `<=` and a later tied city takes over. With `<`, the test `tie-path` returns 0, not 3.

### Cost

There are `n` turns, and each checks at most `n × n` pairs. That is O(n³) time, a million sums at 100 cities. The table takes O(n²) space. Counting reads it once.
