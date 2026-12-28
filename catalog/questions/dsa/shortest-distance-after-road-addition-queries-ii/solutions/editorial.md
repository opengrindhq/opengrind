## Recompute the path after every query

A new road may shorten the trip, or it may change nothing. Which one depends on the roads already there.

The careful start is to work out every distance again after each road. Every road leads to a higher number, so one pass from left to right is enough. A city's distance is 1 plus the smallest distance among the cities with a road into it.

The picture below runs this on the first example, with one row of distances for each new road. Watch how little changes from one row to the next.

<figure data-figure="recompute"></figure>

It is correct, but each row repeats almost all of the row above. With 100,000 cities and 100,000 queries, that is about 10 billion numbers. The time is O(n × q), and the space is O(n + q).

## Mark each skipped city once

Look at what a road saves instead. With only the short roads, the trip takes `n - 1` roads. A road from `u` to `v` skips the cities strictly between them, and each skipped city saves one road.

So it is tempting to subtract `v - u - 1` for every query. The picture below tries that with a second road that lies under the first.

<figure data-figure="twice"></figure>

It returns `[1, 0]`, but the answer is `[1, 1]`. City 2 was already off the trip, so skipping it again saves nothing.

**A city saves one road the first time it is skipped, and nothing after that. So mark each city once, and the answer is `n - 1` minus the number of marked cities.**

We also can't afford to look at marked cities again. A long road may pass over thousands of them. So each city keeps a box that says where to look next. An unmarked city's box holds its own number. When we mark a city, its box points to the city after it. To find the next unmarked city, follow the boxes until one holds its own number.

The picture below runs this on the first example. In the last two steps, watch the third road jump over cities 2 and 4.

<figure data-figure="mark-once"></figure>

### Keeping the walks short

Following boxes one by one can still be slow. After one long road, every box points just one city on, and each later road walks that chain again.

So shorten the chain while walking it. At each stop, copy the number from the box it points to, then jump there. The picture below shows two roads that lie under a longer one. The second walk is shorter because of the first.

<figure data-figure="hops"></figure>

Groups of items that each point towards one leader are called union-find, or a disjoint-set. Shortening the chain on the way is called path compression.

### Why it's correct

No trip can do better: an unmarked city has no road over it, so every trip must stop there.

And one trip does skip every marked city. Take the roads that lie inside no other road. They never cross, so they follow one another along the row, and one trip can use them all. Together they pass over every marked city.

This needs the promise that roads never cross. With six cities and roads `[0, 3]` and `[2, 5]`, four cities are skipped by some road. But no trip can use both roads, so the answer is 3, not 1.

### Cost

Each city is marked at most once, so there are at most `n` marks and `q` more searches. With the shortening, a search takes O(log n) steps on average over the whole run. That makes O((n + q) log n) time. The boxes and the answers take O(n + q) space.
