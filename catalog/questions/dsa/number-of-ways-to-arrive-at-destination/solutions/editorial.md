## List every route

We need two things at once: the least time to the destination, and how many routes take it. While we are still finding routes, we don't know which time is the least.

The simplest way is to walk them all. Start at intersection 0, take each road in turn, and never enter an intersection twice. At the destination, compare the route's minutes with the best so far:

- Quicker: this is the new best, and the count starts again at 1.
- Equal: the count goes up by 1.
- Slower: nothing changes.

The picture below runs the fourth example. Each step finishes one route.

<figure data-figure="every-route"></figure>

It is correct, because every route is compared. But a city with a road between every pair of intersections has more than `(n - 2)!` routes. In the worst case this is O(n!) time, hopeless for 200 intersections. The space is O(n + m), where `m` is the number of roads.

Look at intersection 2 in the tree. Two quickest ways lead into it, and each walks on to 3 by itself. If we knew that 2 has 2 ways, we could pass both on at once.

## Shortest-path search that counts ties

So keep two numbers for each intersection: its best time, and its ways, the number of routes that take that time. An intersection should pass its ways on only when both numbers are final. Which one is final first?

It isn't the one with the fewest roads to it. The picture below counts that way on the test `fewest-roads-trap`, and gets 1 instead of 2.

<figure data-figure="fewest"></figure>

The unsettled intersection with the smallest time is final. Any other way into it must pass another unsettled one, whose time is as large or larger. Every road takes at least 1 minute, so that way arrives later. It can't even tie.

Settle that intersection and try each of its roads. The time on arrival is its best time plus the road's minutes. Compare that with the next intersection's best time:

- Less: write the new time, and replace the ways there with ours. The earlier routes were too slow.
- Equal: add our ways to the ways there. All of them are quickest routes.
- More: do nothing.

This is Dijkstra's algorithm with a count beside each time. A priority queue, which hands over its smallest item first, says who is next.

The picture below runs the same example. Watch the ways of 3. The direct road gives it 1, and a quicker road through 1 replaces that. Then the road from 2 ties, and adds both of its ways.

<figure data-figure="carry"></figure>

### Why it is correct, and what breaks it

The last road of a quickest route comes from an intersection that is itself reached in its best time. That intersection is settled earlier, with its ways final. So each quickest route is counted once, by its last road.

Three slips break it:

- On a tie, replacing the ways instead of adding them. The test `diamond` then gives 1, not 2.
- Leaving out the modulo. In `layered-diamonds` there are 2 to the 30th quickest routes, more than a billion.
- Storing times in 32-bit integers. A route can take almost 200 billion minutes. On `past-32-bits`, a slow route wraps round to a small number and beats the two quickest.

When a time falls, the old entry stays in the queue. It comes out later with a time above the best, and we skip it.

### Cost

Each road is tried once from each end, and each fall in time adds one queue entry. A queue operation costs O(log n), so the time is O((n + m) log n). The road lists and the queue take O(n + m) space.
