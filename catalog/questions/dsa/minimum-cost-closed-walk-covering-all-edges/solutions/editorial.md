## Pair the odd cities by shortest routes

Every road has to be used once, so the time of all the roads is a cost we can't avoid. What's hard is the rest. Which roads must be used again, and how do we use as few minutes as possible on them?

First, if some city can't be reached from the others, no walk exists. Return -1.

### Which cities force a repeat

A walk that passes through a city comes in by one road and goes out by another. The start counts too: the walk leaves it first and comes back to it last. So a walk uses an even number of roads at every city.

The picture below counts the roads at each city.

<figure data-figure="count-roads"></figure>

If every count is even, no repeat is needed: a connected map with even counts always has a round trip that uses each road once. That trip is called an Eulerian circuit. If a city's count is odd, some road there must be used again.

### What a repeat has to look like

Repeat a road from an odd city to an even one, and you only move the trouble. One end is fixed, but the other turns odd. The extra trip must go on until it reaches another odd city. The picture below shows two such trips.

<figure data-figure="extra-trips"></figure>

So every way to pair up the odd cities gives a walk. The number of odd cities is always even, because each road adds one at two cities. Nobody is left without a partner.

It works the other way round as well. Take any walk and look only at its repeats. Leave an odd city along them, and the only place to get stuck is another odd city. So the repeats always contain trips that pair up all the odd cities. Each trip costs at least the cheapest route between its two ends.

The question is now smaller: **pair up the odd cities so that their cheapest routes add up to the least.**

### The cheapest routes

A trip may pass through other cities, and it can beat a direct road. We need the cheapest route between every two cities. With at most 16 cities, Floyd-Warshall is enough: let each city take a turn as a stop on the way. Watch the last turn, where a road that takes 9 loses to a way round that takes 2.

<figure data-figure="cheapest-routes"></figure>

### Why not the closest two first

It is tempting to pair the two closest cities, then the next two. The picture below tries that.

<figure data-figure="closest-first"></figure>

The cheap first pair leaves two far cities with only each other. The test `closest-pair-trap` catches the same mistake.

### Try every partner, and remember each group

So we have to try all the ways to pair. Take the lowest odd city. It must pair with somebody, so try each partner in turn, then pair up the cities that are left.

Written out one by one, 16 odd cities have over two million pairings. But many of them end with the same cities left. The best way to pair those doesn't depend on how the others were paired, so we work it out once for each group.

Store a group as a number, with one bit for each odd city. This is dynamic programming over a bitmask. Taking a pair out clears two bits, so the number gets smaller. Going up from 0, every group we need is ready. The picture below fills the table.

<figure data-figure="best-pairs"></figure>

The extra trips are 1–2 and 3–4, which take 3 + 4 = 7. One best walk is 1, 2, 5, 3, 4, 3, 2, 1. All the roads once take 18, so the answer is 25.

### Cost

Let `k` be the number of odd cities. The routes take O(n³) time. The table has 2ᵏ groups and tries up to `k` partners for each, so it takes O(2ᵏ · k) time. With 16 odd cities that is about a million steps. The space is O(n² + 2ᵏ), for the two tables.
