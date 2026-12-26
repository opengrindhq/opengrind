## Relax every road until nothing improves

The time a road takes is fixed, but the time spent waiting depends on when the vehicle arrives. So adding up the roads alone goes wrong. The picture below does that on a line of three junctions. Watch the clock at junction 1.

<figure data-figure="ignore-waits"></figure>

Say the vehicle arrives at a junction at time `t`. It leaves at the first multiple of the period at or after `t`. Round `t / period` up, then multiply by the period.

Would it ever help to arrive later? The picture below lists the arrivals at one junction.

<figure data-figure="next-departure"></figure>

It never helps. So one number for each junction is enough: the best time, meaning the earliest arrival known. The start has 0 and the rest have none.

Trying a road means leaving one end after its wait, crossing, and keeping the arrival at the other end if it is better. This is called relaxing the road. Relax every road in both directions, and repeat until a whole pass changes nothing.

<figure data-figure="passes"></figure>

It is correct. After `k` passes, every junction whose best route has `k` roads or fewer is right. But a best route can use nearly every junction, and a badly ordered list of roads can fix just one junction in a pass. With `n` junctions and `m` roads, that is O(n × m) time. For 100,000 junctions in a line it can be billions of tries. The best times take O(n) space.

## Search by earliest arrival with waits

Most of those tries use a time that is not final yet, or was used already. If we knew which time was final, we could try that junction's roads once.

Call a junction settled once its time is final and its roads have been relaxed. Among the junctions not settled yet, the smallest time is final too. Every road from a settled junction has been tried already. A better way in would have to pass a junction not settled yet, reached at that time or later. A wait or a road only adds time.

So settle the junction with the smallest time, then take the next smallest. A min-heap, which keeps its smallest item in front, hands it over without a scan. This is Dijkstra's algorithm, with a wait added before each road.

The picture below runs the first example. Watch junction 3: it gets 20 first, then something better.

<figure data-figure="settle"></figure>

### Why it is correct, and what breaks it

The argument needs two facts. No road or wait takes the clock back, and an earlier arrival never leaves later. The second is what the periods could have broken, and rounding up keeps it true.

A junction's time can get better while its old entry is still in the heap. When that entry reaches the front, its time is higher than the best time, so skip it.

- **Waiting on an exact multiple.** Always adding a wait of `period - t % period` waits a full period when `t` is a multiple already. On `exact-green-trap` it returns 7, not 5.
- **Taking the route with the fewest roads.** On `fewest-roads-trap` the direct road takes 30, and three short ones take 6.
- **Stopping too soon.** The destination is done when it leaves the heap, not when it first gets a time. In the picture that first time was 20.

If the start is the destination, it is taken out first, at 0. If the heap runs empty, no route exists, so return -1.

### Cost

Each junction is settled once, so each road is tried at most once from each end. A heap step costs O(log n). That gives O((n + m) log n) time. The road lists, best times and heap take O(n + m) space.
