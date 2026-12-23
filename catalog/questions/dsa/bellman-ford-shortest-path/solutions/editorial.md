## Repeat passes over every route

A route can have a negative cost. So a city can get cheaper long after you thought its cost was final.

Following every path by hand would be correct, but the number of paths explodes as cities are added. The usual shortcut is to take the cheapest waiting city, finish it, and never look at it again. That is Dijkstra's algorithm, and it needs costs that are never negative. The picture below runs it on `negative-edge-trap`. Watch city 1.

<figure data-figure="finished-early"></figure>

So no city can be finished early. Instead, keep the best cost known for each city, and let any route lower it at any time.

A route from `u` to `v` with cost `w` offers city `v` the total `cost[u] + w`. If that is less than `cost[v]`, write it down. This is called relaxing the route. A city still at `1000000000` has no way in yet, so its routes have nothing to offer. Skip them.

Going through the whole list once is a pass. The picture below runs the passes on the first example's routes, listed in an unlucky order. Watch city 3: its first cost is wrong, and a later pass repairs it.

<figure data-figure="lower-costs"></figure>

### How many passes are enough

**Each pass makes the cheapest paths right for at least one more route.** Say the cheapest path to a city ends with the route from `u` to `v`. Once `cost[u]` is right, the next pass tries that route and makes `cost[v]` right too.

The picture below shows the same run, one pass at a time.

<figure data-figure="passes"></figure>

With no negative loop, going round a loop never makes a path cheaper. So some cheapest path to each city visits no city twice, and it has at most V - 1 routes. Here V is the number of cities. So V - 1 passes are always enough. A pass that changes nothing means we can stop sooner. This is the Bellman-Ford algorithm.

### Finding a negative loop

That limit also catches the loop. If pass number V still lowers a cost, more than V - 1 routes were worth taking. Only a negative loop allows that.

But passes from the source see only the cities it can reach. The rule counts a loop anywhere, and `unreachable-loop-trap` hides one between cities 2 and 3. So make this check first, in a run of its own that starts every city at 0. That is like giving each city a free way in, so every loop is in reach.

<figure data-figure="any-loop"></figure>

If some pass changes nothing, no loop is negative. Then we start again from the source alone, because the costs from this check are not the answer.

### Cost

Each pass looks at all E routes. The check takes up to V passes and the run from the source up to V - 1, so the time is O(V · E). Both runs keep one cost for each city, so the space is O(V).

One detail for C++ and Java: during the check, a negative loop can push a cost below what a 32-bit integer holds. Keep the costs in 64 bits.
