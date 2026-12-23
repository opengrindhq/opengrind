## Pass over every link

The signal can reach a node by several routes, and the fastest may use more links than the shortest-looking one. So the first time we find for a node may be too high.

The simplest way is to keep correcting. Write 0 for node `k` and infinity (∞, no time yet) for every other node. Then go through every link `[u, v, w]`. If the time at `u` plus `w` is smaller than the time at `v`, write the smaller one. Lowering a time this way is called relaxing the link.

One pass may not be enough, because a time can be passed on before it is right. The picture below runs the fourth example. Watch node 3: it gets 17, then 13, then 10.

<figure data-figure="passes"></figure>

How many passes are enough? A fastest route never needs to visit a node twice, so it has at most `n - 1` links. The first pass gets the first link of the route right, the second pass the second link, and so on. After `n - 1` passes every time is right, and a pass that changes nothing lets us stop early. This is the Bellman-Ford algorithm.

With `m` links, that is O(n × m) time and O(n) space. For 100 nodes and 6,000 links it is about 600,000 steps. That fits the limits, but most of the work is wasted: a time gets passed on, then falls, and has to be passed on again.

## Settle the nearest node each round

We want to pass on each node's time only once, when it is final. So which node is final?

It isn't the one reached by the fewest links. A breadth-first search assumes that, and keeps the first time each node gets. The picture below shows it fail on the test `trap-fewest-hops`.

<figure data-figure="first-time"></figure>

Call a node waiting until its time is final. The waiting node with the smallest known time is final. Any other way into it must first pass through another waiting node. That node's time is the same or later, and no link takes less than 0. So the other way can't arrive sooner.

Settle that node and try its links, which may lower the times of waiting nodes. Then pick the smallest waiting time again. The picture below runs the same fourth example. Compare its table with the one above: node 5 passes its time on only when it is right, at 6.

<figure data-figure="settle"></figure>

This is Dijkstra's algorithm. Every link is tried once, where the passes above tried all seven links four times.

### Why it is correct, and what breaks it

Each settled time is final, by the argument above. When no waiting node has a time, the search ends. A node still at infinity can't be reached, so the answer is -1. Otherwise the answer is the largest time, whichever node holds it.

The argument needs every link to take 0 or more. A negative link could make a later route arrive sooner. The direction of a link matters too: reading links backwards fails `trap-direction`.

### Cost

Finding the smallest waiting time scans all `n` nodes, once per round, for O(n²). Each link is tried once, for O(m). Together that is O(n² + m) time. The lists of outgoing links and the times take O(n + m) space.

A min-heap, which hands back its smallest item quickly, replaces the scan and gives O(m log n). That wins when a large network has few links per node. Here 6,000 links between 100 nodes is dense, so the plain scan does just as well.
