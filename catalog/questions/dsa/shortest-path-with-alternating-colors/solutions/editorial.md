## Search over (node, next color) pairs

Every edge counts as one, so finding the fewest edges sounds like a standard search. The hard part is the colors: which edges you may take next depends on the edge you just took.

Listing every valid walk isn't an option. Walks may pass through a node again, so there can be endlessly many of them.

Start with the standard search, breadth-first search. It keeps a queue, a line where new arrivals join at the back and leave from the front. Nodes leave in order of distance, and each node joins only once. The picture below adds the color rule: each arrival remembers which color it needs next. Watch what happens to the second walk into node 2.

<figure data-figure="once-per-node"></figure>

Node 3 has a valid walk of three edges, 0 → 1 → 2 → 3, but this search says -1. It kept the shorter walk into node 2, which needs blue next. No blue edge leaves node 2. The longer walk needs red next, and red leads to node 3.

### Two states for each node

**Two walks at the same node can swap endings only if they need the same color next.** So the node alone doesn't say where a walk stands. The node and the next color together do. We call that pair a state.

Each node has two states: "red next" and "blue next". Node 0 starts in both, with 0 edges. From a state, follow only the edges of the color it needs. Each one leads to a node with the other color next, one edge further on.

Now run the same search over states. Each state is taken at most once. The picture below uses the same graph, with one row for each next color. Watch node 2 get two numbers.

<figure data-figure="two-per-node"></figure>

Node 2 has 1 edge with blue next, and 2 edges with red next. The second number is longer, yet node 3 needs it. At the end, each node's answer is the smaller of its two numbers, leaving out a -1. If both are -1, so is the answer. That is node 4's case: the red edge from node 1 needs an arrival by blue, and there is none.

### Why it's correct

Every valid walk is a path through states, and every path through states is a valid walk. Each move costs one edge. The queue hands out states in order of distance, so the first arrival at a state uses the fewest edges. A later arrival at the same state has the same choices ahead and more edges behind it, so skipping it loses nothing.

### Traps

- One mark for each node. On `revisit-trap` this returns -1 for node 3, but the answer is 3.
- Starting only with red next. On `blue-first` node 1 is never reached, but it is one blue edge away.
- Dropping self-loops. An edge from a node to itself still switches the color, and that can open a way on.

### Cost

There are `2n` states. Each is taken at most once, and each edge is followed at most once, from the one state that needs its color. With E edges in total, that is O(n + E) time. The edge lists, the distances and the queue take O(n + E) space.
