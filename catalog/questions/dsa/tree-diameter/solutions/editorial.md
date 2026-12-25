## Search from every node

A longest path is easy to measure once you stand at one of its ends. The hard part is that nothing in the list of edges says where an end is.

The simplest way is to try every node as the start. Walk outward from it, nearest nodes first, and count the edges to each node. This kind of walk is a breadth-first search. The largest distance is the longest path from that start, and the best over all starts is the diameter.

The picture below does this on the first example, one start at a time. Watch the last column, which holds the largest distance in each row.

<figure data-figure="every-start"></figure>

It is correct, because every node gets its turn, the ends of a longest path included. But each walk visits all `n` nodes. That is O(n²) time: 100 million visits for 10,000 nodes. The space is O(n), for the lists of neighbours and one walk's distances.

Only the rows of nodes 1 and 5 reach the answer. If we knew one of those ends, a single walk would do.

## Two searches

One walk finds an end for us. **The farthest node from any start is an end of a longest path.**

The picture below shows why on a small tree with three equal legs. A longest path is drawn that misses the farthest node. Then one of its halves is swapped.

<figure data-figure="swap"></figure>

So walk from node 0 and keep the farthest node it finds. Then walk again from that node. The largest distance in the second walk is the diameter.

The picture below runs both walks on the first example. Watch `far` move outward, then become the start of the second walk.

<figure data-figure="two-walks"></figure>

The first walk gets only 3 edges away, because node 0 is inside the longest path. The second walk starts at an end, so it measures all 4.

### Why it works from any start

The start may also be off to one side of the longest path. Let `x` be the node of that path nearest to the start. Cut the path at `x` into two halves.

The farthest node is at least as far from `x` as both ends are. If an end were farther from `x`, it would be farther from the start too. The way from `x` to the farthest node can run along one half at most. Swap that half for it (either half, if it runs along neither), and the path is no shorter. So a longest path ends at the farthest node.

### Two near misses

Stopping after the first walk fails on `one-sweep-trap`. Node 0 is inside the longest path there, so the walk reaches 3 edges and the answer is 4.

Adding the two deepest branches at node 0 fails on `root-branch-trap`. The longest path turns at node 1 and never touches node 0. That sum gives 4, and the answer is 6.

### Cost

Each walk visits every node and crosses every edge a fixed number of times. Two walks are O(n) time. The neighbours, the distances and the queue take O(n) space.
