## Search from every node

A tree needs two things at once. Every node is joined to every other, and there is no loop. A graph can pass one test and fail the other.

Start with a count. A tree on `n` nodes has exactly `n - 1` edges. With fewer, some node is cut off. With more, some edge closes a loop. So a wrong count means `false` at once.

The right count is not enough, though. The second example has four edges for five nodes. Nodes 1, 2 and 3 form a loop, and node 4 is left alone.

So after the count, check that every node can be reached. The simplest way is to search from each node in turn. A search follows the edges out of its start, then the edges out of those nodes, and counts every node it meets. An edge has no direction, so a search crosses it either way. If every search reaches all `n` nodes, the graph is a tree.

The question's picture is only the input. The runs below use other examples, where each step shows more. This one is the fourth example: six nodes, five edges.

<figure data-figure="every-start"></figure>

It is correct, but each search walks every edge again. One search costs O(n + m) time, for `m` edges, and there are `n` searches: O(n × (n + m)) time. The lists of each node's neighbours take O(n + m) space. In fact one search from node 0 would do, since every search gives the same answer. The next approach needs no lists at all, and spots a loop the moment its edge is read.

## Union-find

The key fact: an edge closes a loop exactly when its two ends are already joined by earlier edges. The new edge is then a second way between them.

So keep groups of nodes that earlier edges have joined. Each node has a parent. A node that is its own parent is a root. Its group is every node whose parents lead to it. Following parents up to the root is `find`.

For each edge, find the root of each end. Two different roots mean two groups, so no path joins the ends yet. Make one root the other's parent, and the two groups become one. The same root means the ends are already joined, so the edge closes a loop and the answer is `false`.

The picture below reads the fourth example's edges in order. Watch the table of parents: each edge changes one root's parent, and one fewer node is its own parent.

<figure data-figure="join"></figure>

When an edge lands inside one group, the run stops. The picture below reads the second example, where nodes 1, 2 and 3 form a loop.

<figure data-figure="loop"></figure>

### Why nothing is missed

There are `n - 1` edges. Every edge that passes joins two groups into one. So if none closes a loop, the `n` groups end as one: every node is joined, and there is no loop. If one does close a loop, the graph is not a tree. Either way the answer is right.

Drop the count check, and this breaks. On `two-isolated`, two nodes and no edges, nothing closes a loop, yet the nodes are apart.

The two wrong ideas each check one half. Trusting the count alone passes `edge-count-trap`, a triangle with a fourth node left out. Checking only that every node is reached passes `connected-cycle-trap`, where a loop still reaches all four nodes.

### Cost

Each edge costs two finds. On the way up, `find` points each node it passes at its grandparent. This is path halving. The loop picture's last step shows it: node 1 now points straight at 3.

A join hangs one root under the other by edge order, not the smaller group under the larger. With path halving but no join by size, a find costs O(log n) amortized. So the run takes O(m log n) time, which is O(n log n) since the count check leaves m = n - 1. The parents take O(n) space. Joining by size too would make the run nearly linear.
