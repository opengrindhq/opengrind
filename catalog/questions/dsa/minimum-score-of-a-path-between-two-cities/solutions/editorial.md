## Walk everything reachable from city 1

We can't try every route and keep the best score. A route may repeat roads, so there is no end to the list of routes. The way out is to stop asking about routes and ask about roads: which roads can a route use at all?

A road that leads to a dead end looks useless, because it doesn't bring us closer to city `n`. The picture below sends a route down one anyway.

<figure data-figure="out-and-back"></figure>

**A route may repeat roads, so it can go out to any road it can get to, cross it, come back, and still finish at city `n`.** So every road we can get to from city 1 can be on a route. The smallest score is the length of the shortest of them.

Now we only need to visit each of those roads. Start at city 1 and look at all its roads. Each city at the far end of one joins a waiting line, unless we have met it before. Then take the next city from the line and do the same, until no city is waiting. This is breadth-first search.

The picture below runs it on the same example. Watch what happens at city 7, where the route has to end. The walk goes on, and the shortest road turns up two cities later.

<figure data-figure="walk"></figure>

The order of the visits doesn't matter, because we look at the same roads either way. Depth-first search works just as well.

### Why it's correct

The answer can't be lower. Every road on a route from city 1 is a road we can get to, and we took the shortest of those.

The answer can be that low. Go from city 1 to that shortest road, cross it, and come back the same way. Then follow any route to city `n`. The input promises there is one. No road on the way is shorter, so the score is exactly that length.

### The near misses

Stopping when city `n` comes off the waiting line is the easy mistake. On the fourth example that returns 5, because the road of length 2 hasn't been looked at yet. The answer is 2.

Taking the shortest road of the whole input is wrong too. In the same example, the road of length 1 joins cities 5 and 6, and no route from city 1 gets there.

### Cost

Call the number of roads `m`. Each city is taken from the line at most once, and each road is looked at twice at most, once from each end. That is O(n + m) time. The lists of roads at each city, the marks for cities we have met and the waiting line take O(n + m) space.
