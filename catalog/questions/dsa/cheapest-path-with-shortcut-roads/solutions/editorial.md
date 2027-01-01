## Sweep until nothing changes

You can walk anywhere, so there are far too many routes to list. First we need to know which points matter.

Think about stopping somewhere no road starts. All you can do there is walk on. The picture below compares such a stop with walking straight.

<figure data-figure="stops"></figure>

So only the start, the goal and the two ends of each road matter. Call these the key points. With `n` shortcuts there are `2n + 2` of them.

Now keep the best cost known for each key point. The start costs 0, and the rest are unknown. From each point in turn, try the walk to every other point. If a road starts there, try the ride too. Write down any cost that falls.

One sweep may not be enough. The picture below shows the costs after each sweep of the fourth example. Watch `(12, 2)`: its turn comes before its own best cost is known.

<figure data-figure="sweep"></figure>

We stop when a sweep changes nothing. This is the idea behind the Bellman-Ford algorithm.

It is correct, but it repeats itself. One sweep tries every pair of key points, which is O(n²) work. With the roads in a bad order, each sweep may settle only a few more points. So the time is O(n³) at worst. The space is O(n), for the points and their costs.

## Settle the cheapest point first

The sweeps waste work because they leave points too early, before their costs are final. If we knew a cost could never fall again, we would work from that point once.

One such cost is always in plain sight: **the smallest cost among the points not yet settled is final.** To settle a point means to call its cost final. Any other way to reach it must come through another unsettled point. That point already costs at least as much, and no walk or ride costs less than 0.

So repeat three things:

1. Take the unsettled point with the smallest cost, and settle it.
2. Try the walk from it to every other point.
3. If a road starts there, try the ride to the road's end.

A cost changes only when the new one is smaller. The picture below runs this on the same example. Watch the blue costs fall, until each point's turn comes.

<figure data-figure="settle"></figure>

The goal's cost fell from 20 to 17 to 16. This method is called Dijkstra's algorithm. The usual version walks along given edges. Here every pair of key points is joined by a walk, and the roads add a few one-way edges.

### Two ideas that fail

- **Ride at most one road.** It seems enough to compare each road with the straight walk. But the best route above rides two roads. On `two-hops` this idea returns 13, and the answer is 12.
- **Ride a road backwards.** A road joins its start to its end, never the other way. On `one-way-trap` a two-way road gives 3, and the answer is 8.

A road is also never an order. In the third example the road costs only 1, but reaching it costs more than the whole walk. Because we keep the smaller cost each time, such a road changes nothing for the goal.

### Cost

There are `2n + 2` key points, and each is settled once. Settling one takes two passes over the points: one to find the smallest cost, and one to try the walks. That is O(n²) time, about 320,000 small steps for 200 shortcuts. The points, costs and settled marks take O(n) space.

A heap, which hands over the smallest item quickly, doesn't help here. Every point can walk to every other, so there are already O(n²) walks to try.
