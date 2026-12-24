## Relax every link until nothing improves

The best route may use more links than a shorter one, or start with an unlikely link. So the first chance we find for a node may be too low.

The simplest way is to keep correcting. Write 1 for the start node and 0 for every other node. Then go through every link. If the chance at one end times the link's chance beats the chance at the other end, write the better one. Raising a chance this way is called relaxing the link. Links work both ways, so try each one in both directions.

One sweep over the links may not be enough, because a chance can be passed on before it is right. The picture below runs the fourth example. Watch nodes 1 and 2: node 2 gets its chance from node 1 too early, and has to be corrected a sweep later.

<figure data-figure="sweeps"></figure>

When a whole sweep changes nothing, no link can improve any chance, and we are done. A best route never needs to visit a node twice, so it has at most `n - 1` links. Each sweep gets at least one more of them right. This is the Bellman-Ford algorithm.

With V nodes and E links, that is O(V × E) time in the worst case and O(V) space. For 10,000 nodes in a line, listed from the far end, it takes about 10,000 sweeps over the list. That is too slow.

## Settle the most promising node first

We want to pass on each node's chance only once, when it is final. So which node should come next?

It is tempting to walk from the start and always take the strongest link. The picture below shows that walk fail on the test `greedy-trap`.

<figure data-figure="strongest-link"></figure>

The walk compares single links. We should compare whole routes.

No link has a chance above 1, so a route never gains by growing. Look at all the routes found so far and take the one with the highest chance. No other route can grow into a better way to that node, so its chance is final. The node is settled.

Then try its links, which may raise other nodes, and take the highest waiting chance again. A max-heap keeps the waiting routes and hands back the highest one quickly.

The picture below runs the fourth example again. Watch node 1: its first chance, 0.25, is beaten by 0.45 before it is ever used.

<figure data-figure="settle"></figure>

This is Dijkstra's algorithm, with chances multiplied where it usually adds distances.

### Why it is correct, and what breaks it

Every waiting route has the taken chance or less, and more links can only keep it or lower it. So nothing found later beats a node's first taken chance. That holds for the end node too, so we can stop when it is taken.

Stopping earlier is the common mistake. When the end node first goes into the heap, its chance may still be beaten. In the picture it goes in at 0.15, but the answer is 0.189.

The heap may hold an old entry for a node that has since got a better chance. We skip it when it comes out. If the heap runs empty before the end node is taken, no route has a chance above 0, so we return 0.

### Cost

Each node's links are tried once, so each link adds at most two heap entries. Every push and take costs O(log V). That is O((V + E) log V) time. The lists of links, the best chances and the heap take O(V + E) space.
