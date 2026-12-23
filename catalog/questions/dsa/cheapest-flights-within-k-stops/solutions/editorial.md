## Try every route with at most k stops

The cheapest trip may make too many stops, and the trip with the fewest stops may be dear. So we have to watch two things at once: the price and the number of flights.

The limit is easier to use as a count of flights. A trip with `k` stops takes `k + 1` flights, because the last one lands at the destination.

The simplest way is to follow every route from the start. Add up the prices as we go. Turn back when a route reaches the destination, or when it has used its `k + 1` flights. Keep the lowest price that arrives. We can skip any route that returns to a city, because a loop only adds cost and flights.

Watch city 3 below. Two routes reach it, and the cheaper one is no use.

<figure data-figure="every-route"></figure>

This is correct, because no allowed route without a loop is skipped. But the number of routes multiplies with every flight. With 100 cities and thousands of flights there are far too many to follow. That is O(n!) time in the worst case. The space is O(n + E), where `E` is the number of flights: the lists of flights out of each city, and the current route.

## Relax every flight in k plus one rounds

Many routes pass through the same city after the same number of flights. Only the cheapest of them matters, because whatever comes next costs the same for all.

So keep one row of costs, the cheapest way to each city within a given number of flights. A trip to city `b` with one more flight is a trip to some city `a`, then the flight from `a` to `b`. **One row of costs is therefore enough to work out the next.**

Start with 0 for `src` and infinity for every other city. Then run `k + 1` rounds. Each round copies the costs into `before`. For every flight it works out `before[a] + price`, and keeps that as the cost of `b` if it is lower. Lowering a cost this way is called relaxing the flight, and doing it for all flights in rounds is the Bellman-Ford algorithm.

In the last step below, city 3 gets cheaper. Watch which row the flight to city 4 starts from.

<figure data-figure="rounds"></figure>

### Why the copy matters

After round `j`, each cost is the cheapest trip within `j` flights. That holds because a round reads only the row before it, so it adds exactly one flight to any trip.

Without the copy, a flight can start from a cost written a moment ago in the same round. One round then takes two flights, and a stop slips in uncounted. The test `trap-same-round-chain` catches it.

<figure data-figure="no-copy"></figure>

The other slip is running `k` rounds. That leaves out the last flight: `trap-one-stop-off` allows one stop and needs two flights, so one round finds no trip.

### Cost

There are `k + 1` rounds. Each copies `n` costs and looks at every flight once, so the time is O((k + 1) · (n + E)). At the limits that is about 500,000 steps. The two rows of costs take O(n) space.
