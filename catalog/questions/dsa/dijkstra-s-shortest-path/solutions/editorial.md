## Scan for the nearest town each step

A town can often be reached by several routes, and the quickest may use more roads than the direct one. So the first time we find for a town may be too high.

Counting roads doesn't help. On the test `weights-ignored-trap`, the direct road to town 1 takes 10 minutes, but two roads through town 2 take 2. A breadth-first search, which goes outward by number of roads, gets this wrong.

So keep the best time known for every town, and let it fall. Write 0 for the source, and `1000000000` for the rest, meaning no time yet. If the time at one end of a road plus the road's minutes beats the time at the other end, write the smaller one. This is called relaxing the road.

A town's roads should be tried once, when its time is final. Which time is final? The smallest one among the unfinished towns. Any other way into that town must come through another unfinished town. That town's time is the same or later, and no road takes less than 0 minutes. So the other way can't arrive sooner.

Finish that town, try its roads, and look for the smallest again. The picture below runs the fourth example. Watch town 1: it gets 7 first, then falls to 5 before it is finished.

<figure data-figure="scan"></figure>

It is correct, but look at the grid of reads. With `V` towns, each round reads all `V` times to pick one. With `E` roads, each tried from both ends, that is O(V² + E) time. For 10,000 towns it is about 100 million reads just to choose towns. The lists of roads and the times take O(V + E) space.

## Heap of towns by distance

The scan answers the same question every round: which waiting time is the smallest? A min-heap, which always keeps its smallest item in front, answers it without reading the rest.

Put a time and its town in the heap each time a town's best time falls. Then take out the front entry and try that town's roads. This is Dijkstra's algorithm.

One thing needs care. When a time falls, the old entry is still somewhere in the heap. Finding it to remove it would be slow, so leave it there. When it reaches the front, its time is higher than the town's best time, so skip it.

The picture below runs the same example. Watch the 7 for town 1: it goes in first, 5 overtakes it, and it is crossed out when it comes to the front.

<figure data-figure="heap"></figure>

### Why it is correct, and what breaks it

The first entry taken out for a town holds its best time, and that time is final by the argument above. Later entries for the same town are skipped or change nothing. When the heap is empty, a town that never got a time can't be reached, so its `1000000000` is the answer.

A town is finished when it is taken out, not when it is put in. Town 1 went in at 7, and stopping there would have missed the 5.

Every road works both ways, so it goes into the list of both its towns. Storing it once fails `one-way-trap`. And the argument needs roads of 0 minutes or more. A negative road could make a finished town cheaper.

### Cost

Each road is tried at most once from each end, so at most about `2E` entries go into the heap. Putting one in or taking one out costs O(log V). That gives O((V + E) log V) time. The lists of roads and the heap take O(V + E) space.

The heap wins when each town has few roads. If nearly every pair of towns had a road, the scan's O(V²) would be the better one.
