## Walk to each city

Both starts may reach many of the same cities, and the first one they share isn't always the best. So we need both trips to every city before we can choose.

The simplest way is to test the cities one by one. To test a city, walk from `node1` until you reach it, then walk from `node2`. If both walks arrive, the longer trip is the city's cost. Keep the city with the smallest cost.

A walk may never arrive. It stops when the roads run out. On a loop they never do, so it also stops after looking at `n` cities. By then it has seen every city it can reach.

The picture below runs this on the fourth example. Watch the row of roads: nearly the same ones turn blue at every step.

<figure data-figure="each-city"></figure>

This is correct, because every city gets its two trips measured. But testing one city can take `2n` steps, and there are `n` cities. That is O(n²) time and O(1) space, too slow for 100,000 cities.

## Walk both, then scan

Each city has at most one road out. So a start has only one route, and every city it can reach lies on that route. One walk along it passes them all, and the number of roads so far is the trip to each.

So walk once from each start. At each city, write down how many roads it took. Stop when the roads run out, or at a city this walk has already written on. That second case is a loop, and going round again would only find longer trips.

The picture below makes both walks. Watch each row fill with 0, 1, 2 and so on, in the order the walk meets the cities.

<figure data-figure="two-walks"></figure>

Now each city has its two trips in one column. Scan the columns in order. Skip a city if either trip is missing. Otherwise take the longer trip, and keep the city where it is smallest.

<figure data-figure="scan"></figure>

A walk like this, one road further at a time, is what breadth-first search becomes when each city has a single road out. Depth-first search gives the same trips here, for the same reason.

### Why it's correct

A walk never repeats a city, so the number it writes is the shortest trip there. A city left at `-1` can't be reached from that start. The scan then compares every meeting point, so it can't miss the best one.

The scan goes from city 0 upward and replaces the best only when the new cost is strictly smaller. So a tie keeps the smaller number, as cities 1 and 3 show in the picture.

### Trap: stopping at the first shared city

It is tempting to walk from `node1` and return the first city `node2` also reaches. That city is the nearest to `node1`, but it may be far from `node2`. The picture below shows it on `edges = [1, 2, 3, 0]`, with the starts at 0 and 1.

<figure data-figure="first-shared"></figure>

### Trap: adding the two trips

The cost is the longer trip, not the total. Take `edges = [1, 0, 1]` with the starts at 0 and 2. City 0 has trips 0 and 2, and city 1 has trips 1 and 1. Both totals are 2, so a version that adds them returns 0. The longer trips are 2 and 1, so the answer is 1.

### Cost

Each walk writes on a city at most once, so it takes at most `n` steps. The scan takes `n` more. That is O(n) time. The two rows of trips hold `n` numbers each, so it is O(n) space.
