## Walk every path

There is no single target here. A path from the source may stop at any node, and every one of them counts.

The simplest way is to walk them all. Start at the source, follow every edge out of each node, and add one each time the walk reaches a node. Each arrival is one path, and it is a different path every time.

The picture below runs the second example. Watch what happens after node 3.

<figure data-figure="every-walk"></figure>

The test `middle-node-trap` catches code that adds one only where no edge leaves the node. A path that stops halfway is still a path.

<figure data-figure="ends-only"></figure>

The walk takes one step for each path, so the time is the number of paths. That number can be huge. Say one path splits in two and joins again, and this happens over and over. Each time, the number of paths doubles. After 30 such splits there are over a billion. The space is O(V + E), for the lists of edges and the calls still open, where `V` is the number of nodes and `E` the number of edges.

## Pass counts along edges, in order

In the walk, two paths met at node 3, and both went on in exactly the same way. So we don't need the paths themselves. We only need to know how many there are at each node.

A path to a node, other than the source's path with no edges, comes along one last edge. So the ways to reach a node are the ways of all the nodes pointing into it, added together. The source starts with one way.

That sum is only right if every node pointing into it is finished. Going by node number can fail, because an edge may go from a larger number to a smaller one. The test `reverse-chain` catches it.

So first build an order where every node comes after the nodes pointing into it. Count the edges into each node. A node with none left joins the order. Taking a node ticks off the edges that leave it.

<figure data-figure="line-up"></figure>

This is called a topological order, and the method is Kahn's algorithm. The graph has no cycles, so every node gets a place.

Now go down the order once. Each node adds its ways to the nodes its edges point at. In the picture below, node 3 collects from both node 1 and node 2 before its turn.

<figure data-figure="pass-on"></figure>

### Why it is correct

When a node is taken, all the nodes pointing into it were taken earlier. They have passed on their ways, so its count is final. No path is missed, and none is counted twice, because each path has just one last edge. A node the source can't reach still holds 0 and passes on nothing.

Only the source may start with one way. The test `unreachable-branch` has another node with no edge into it. Starting that node with one way gives 7 instead of 3.

<figure data-figure="extra-starts"></figure>

That node must still be in the order. Its edge into node 6 has to be ticked off, or node 6 would wait forever.

The counts double quickly, so take the remainder at every addition. In a fixed-size integer, waiting until the end is too late.

### Cost

Each edge is used once to build the order and once to pass on ways. That is O(V + E) time. The lists of edges, the order and the counts take O(V + E) space.
