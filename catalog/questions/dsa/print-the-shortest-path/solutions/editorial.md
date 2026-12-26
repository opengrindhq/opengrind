## Try every road again and again

A town can often be reached by several routes, and the direct road may be the slow one. So the first time we find for a town may be too high, and we must also remember how we got there.

Keep the best time known for every town. Write 0 for town 1 and leave the rest blank. A road can pass a time on: the time at one end plus the road's hours. When that beats the time at the other end, write the lower one, and note which town it came from. This is called relaxing the road.

The simplest plan is to try every road, in both directions, `n - 1` times over. The picture below shows the times change on the first example. Watch towns 3 and 5: each gets a time that later falls.

<figure data-figure="every-road"></figure>

**Why `n - 1` passes?** A quickest route visits no town twice, so it has at most `n - 1` roads. Each pass gets at least one more road of it right. Here one pass was enough, by luck of the order. The test `dead-end-start` lists the first road of its route last, so it needs two.

**The cost.** With `m` roads, that is O(n × m) time and O(n) space. For 10,000 towns and 20,000 roads, tried both ways, it is about 400 million tries. Nearly all of them change nothing.

## Finish one town at a time

If each town's roads were tried once, when its time could no longer fall, there would be no waste. But in which order?

Going outward by number of roads, a breadth-first search, is the tempting one. It gets the test `fewest-roads-not-quickest` wrong. Watch town 4: its route is fixed the moment it is found.

<figure data-figure="fewest"></figure>

Order the towns by hours instead. The insight: the smallest time still waiting is final. Any other way into that town passes through a waiting town. That town's time is the same or more, and every road adds hours.

A min-heap, which keeps its smallest item in front, hands us that town. This is Dijkstra's algorithm. Each time a town's time falls, put the new time in the heap. The old entry stays there, so skip it when it comes out.

In the picture below, watch the last row of the table. Town 5 gets 7 hours by way of town 2, then 4 by way of town 3. Both the time and the town it came from change together.

<figure data-figure="finish"></figure>

### Print the route

The table now says, for each town, which town comes before it. So the route can be read from the end.

<figure data-figure="walk-back"></figure>

If town `n` never got a time, no route exists, so return `[-1]` before walking back.

### Why it is correct, and what breaks it

Each town's best time is final when it is first taken out. The town it came from was finished before it, so walking back always reaches town 1. The hours on that walk add up to the time we return.

Every road must go into the list of both its towns. Here is what happens on `roads-listed-backwards` when it doesn't.

<figure data-figure="one-way"></figure>

Two roads between the same towns need no special care, because the lower time wins. On a tie, the first route found stays, and any quickest route is accepted.

### Cost

Each road is tried at most twice, once from each end, so at most about `2m` entries go into the heap. Each one costs O(log m) to put in and take out. That is O((n + m) log m) time. The lists of roads, the table and the heap take O(n + m) space.
