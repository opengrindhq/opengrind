## Join the edges of every cycle

A component is a group of edges, and nothing in the input says where one group ends and the next begins. Two groups can even share a node. The rule we have is about cycles: edges on one cycle belong together.

So build the graph one edge at a time, and watch for cycles. A new edge starts as a component of its own. Before adding it, look for a path between its two ends along the edges already added.

- No path: the new edge closes no cycle, so it stays alone for now.
- A path: the path and the new edge make a cycle. Every component with an edge on that path joins the new edge's component.

The picture below does this on the fourth example. Watch the letters under the edges when the last one goes in.

<figure data-figure="add-edges"></figure>

Each join comes from a real cycle, so it is allowed. None is missed either. The last edge of any cycle always finds its ends joined. The search may find another path than the one on that cycle. Where the two paths differ, they make cycles of their own, and those were joined before. So joining along one path brings in the other.

But every edge searches the graph again. With `n` nodes and `m` edges, that is O(m × (n + m)) time, about 200 million steps at the largest sizes. The space is O(n + m).

## One depth-first pass with low values

We only need the number of components, not the edges in each. So find one thing that every component has exactly once, and count that.

Walk the graph depth-first: always go down to a new node when there is one, and turn back only when there is none. A node first reached from `p` is a child of `p`, and hangs below it. In each component, one node is reached first. That is its highest node. The picture below shows the edges the walk takes down from those highest nodes.

<figure data-figure="way-in"></figure>

Each component has exactly one such edge. From the highest node, the walk goes down into the component once. The rest of it can be reached without passing that node again, so the walk sees all of it before it comes back up.

### Spotting the way in

Give each node a number when the walk first reaches it. Along the way down, a smaller number is higher up. Also keep a low for each node: the smallest number that it, or anything below it, can get back to over one edge up. This is called its low-link value.

A low starts at the node's own number. It falls in two ways:

- The node has another edge to a node already reached. Take that node's number, if it is smaller.
- A child is finished. Take the child's low, if it is smaller.

Each time a child of `p` is finished, compare its low with the number of `p`. If the low is smaller, the child's part gets above `p`, so the edge down to it belongs to a component that started higher up. Otherwise nothing down there gets above `p`. Then `p` is the highest node of a component, and we count one.

The picture below runs this on the same graph. Each time the walk comes back from a child, watch the two numbers it compares.

<figure data-figure="one-walk"></figure>

### Equal counts too

Node 5 finishes with a low equal to the number of node 3. The cycle comes back to 3 and stops there, so 3 is its highest node. Testing with `>` counts only the edges that lie on no cycle. On the test `triangle` it returns 0, and the answer is 1.

### Take the number, not the low

When an edge leads to a node already reached, use that node's number. Its low may come from another component above it. In the first example, two triangles share node 3. Taking the low of 3 makes the second triangle seem to get above 3, and the count is 1 where it should be 2.

### More than one piece

A walk only reaches the nodes joined to its start. So start another walk from every node with edges that is not reached yet.

### Cost

Each node is entered once, and each edge is looked at from both ends. That is O(n + m) time. The lists of neighbours and the path down take O(n + m) space. This is Tarjan's algorithm.
