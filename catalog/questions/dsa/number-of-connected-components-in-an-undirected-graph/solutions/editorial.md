## Relabel the groups on each edge

The edges come in any order, and a group can be linked through many of them. So you can't tell a node's group from its own edges.

Start from no edges at all. Then every node is a group of its own, so there are `n` groups. Now add the edges one at a time and keep the groups up to date.

Give each node a label, its own number at first. A group is the nodes that share a label. For an edge `[a, b]`, read both labels. If they differ, the edge links two groups. Rename every node that carries `b`'s label to `a`'s label, and the two groups share one label. If they match, earlier edges already link `a` and `b`, so nothing changes. At the end, each group has one label and no two groups share one. So the answer is how many different labels are left.

The picture below runs this on the first example. Watch the label row: one edge renames two nodes at once, and the last edge changes nothing.

<figure data-figure="relabel"></figure>

This is correct, but slow. Each edge that links two groups reads all `n` labels to find the nodes to rename. At most `n - 1` edges do, since each leaves one fewer group, and every other edge costs two reads. So the time is O(n^2 + m), for `m` edges, and the labels take O(n) space.

## Merge groups with union-find

The renaming is the slow part. Instead of giving every node of a group the same label, let each node point at a parent in its group. A node that is its own parent is a root, and it names the group. To find a node's group, follow parents up to the root. That walk is `find`.

Now joining two groups is one write. For an edge, find the root of each end. Two different roots mean two groups: make one root the other's parent, and every node under it now leads to the new root. The same root means the ends are already linked, and the edge closes a loop.

So the count needs no labels at the end. Start `groups` at `n`, and take one away for every edge that joins two roots. The picture below runs the same example. Watch `groups`: it drops on each join and stays put on the loop.

<figure data-figure="join"></figure>

### Why nothing is missed

An edge either joins two groups, which leaves one fewer, or lands inside one group, which changes nothing. There is no third case. So after the last edge, `groups` is `n` minus the joins, which is the number of groups left.

Nodes with no edges need no work: they start as roots and stay roots, and `n` already counts them.

The tempting shortcut is `n` minus the number of edges. It counts every edge as a join. On `triangle`, three nodes with three edges, it gives 0. The third edge closes a loop, so the answer is 1.

### Cost

Each edge costs two finds. On the way up, `find` points each node it passes at its grandparent. This is path halving, and the last step of the picture shows it: node 0 now points straight at 3. A join hangs one root under the other by edge order, not the smaller group under the larger. With path halving but no join by size, a find costs O(log n) amortized. So the time is O(n + m log n), and the parents take O(n) space. Joining by size too would make it nearly linear.
