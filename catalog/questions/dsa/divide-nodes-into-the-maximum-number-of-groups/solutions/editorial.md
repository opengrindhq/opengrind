## Try every node as the start

An edge says that two group numbers are 1 apart. It doesn't say which end is higher. So the hard part is all those free choices.

The simplest way is to try them all. Each of the `n` nodes could go in any of `n` groups, which makes n^n splits to check. With only 10 nodes that is already 10 billion.

### One start settles the piece

Most of those choices can be skipped. Pick a node, the **start**, and put it in group 1. One edge moves the group number by exactly 1. So a node `d` edges away can be at most in group `d + 1`.

The picture below gives every node that highest group, and compares it with another split. Watch the row "highest group": each number matches or beats the one in the row "this split".

<figure data-figure="best-split"></figure>

To find the distances, search outward from the start, nearest nodes first (breadth-first search). The nodes at one distance form a **ring**, and each ring is one group. The number of groups is the largest distance plus 1.

### The start matters

The picture below searches from one node only, on `smallest-start-trap`. Node 1 is in the middle, so the search ends with 2 groups. The answer is 3, from node 2 or node 3.

<figure data-figure="one-start"></figure>

So search from every node, and keep the best count.

### Several pieces

One search reaches only its own piece of the graph. Keep a best count for each piece, named by its smallest node. No edge joins two pieces, so their groups never have to mix. Number the groups of one piece after those of another, and the counts add up.

The picture below runs this on the second example. Watch the best counts, and why start 3 leaves them unchanged.

<figure data-figure="every-start"></figure>

A node with no edges is a piece with 1 group. That is why the third example gives 2 + 1 = 3.

### When no split works

A search may meet an edge with both ends in the same ring. The picture below runs `odd-cycle-trap`, a triangle with a tail.

<figure data-figure="clash"></figure>

Such an edge closes a loop with an odd number of edges, and no split can fix that. One bad piece is enough: the answer is `-1` for the whole graph. Leave out this check and the same test returns 3.

### Why it's correct

If no edge lies inside a ring, the rings are a split that works. The two ends of an edge are never more than 1 apart in distance, and here they are never equal. So their groups differ by exactly 1.

No split does better. Take any split and look at one piece. Call one of its nodes in the lowest group `s`. A node `d` edges from `s` is at most `d` groups higher. So the piece has no more groups than the search from `s` finds. We search from every node, so we search from `s` too.

Every group holds a node. So the whole graph fills no more groups than the counts of its pieces added up.

### Cost

One search visits each node and each of the `m` edges a fixed number of times. There are `n` searches, so the time is O(n × (n + m)). With 500 nodes and 10,000 edges that is about 10 million steps.

The neighbour lists take O(n + m) space. Each search needs only one distance per node and a queue.
