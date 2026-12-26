## Recount the roads for every pair

Counting the roads at one city is easy. The hard part is a pair: a road between the two cities touches both, and it must count once.

The simplest way avoids that problem. Take a pair, read the whole road list, and count each road that touches either city. A road is one entry in the list, so it can't count twice. Do this for every pair and keep the largest count.

The picture below runs this on the fourth example. Watch the top rows: the same five roads are read again for each of the ten pairs.

<figure data-figure="reread"></figure>

It is correct, but it repeats itself. With 100 cities and every road built, there are 4,950 pairs and 4,950 roads. That is about 24.5 million reads. The time is O(n² × E), where E is the number of roads, and the space is O(1).

## Count each city's roads, then try every pair

How many roads a city has does not depend on its partner. So why count them again for each pair? Count once, then add two counts.

The sum has one flaw. The picture below adds the roads at two joined cities, and the road between them is in both counts.

<figure data-figure="shared-road"></figure>

So a pair's rank is the two counts added, minus one if a road joins the pair. A city's count is also called its degree.

This needs two facts from the roads: each city's count, and which pairs are joined. One pass collects both. Keep the joined pairs in a hash set, which answers "is this pair in it?" in constant time. A road may be written `[4, 2]` or `[2, 4]`, so always store the smaller city first.

<figure data-figure="count-roads"></figure>

Now work out every pair. Watch the columns for cities 0 and 1, and for cities 1 and 4. Both add 3 and 2, but only the first pair shares a road.

<figure data-figure="add-counts"></figure>

### Why it's correct

A road that touches only one of the two cities is in one count. A road that touches both must be the road between them, and there is at most one. So taking one away for a joined pair leaves every road counted once. We try every pair, so the largest rank can't be missed.

Forgetting to take one away fails on `trap-double-count`. One road joins cities 0 and 1, and the sum says 2.

### Why not just the two busiest cities?

In the picture, city 1 is the busiest, and cities 0, 2 and 4 tie for second. Cities 0 and 2 each share a road with city 1, so those pairs reach 4. City 4 doesn't, so its pair reaches 5. Picking any two busy cities can pick the wrong one of a tie. Checking every pair avoids this, and there are at most 4,950.

### Cost

The first pass reads each road once. Then there are n × (n − 1) / 2 pairs, and each takes one sum and one lookup. That is O(n² + E) time. The space is O(n + E): one count for each city and one entry for each road.
