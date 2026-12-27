## Search from each node

Two nodes with the same value are easy to spot. What decides whether they count is the biggest node on the path between them.

A single node always counts, so the total starts at `n`. For the pairs, start a search at each node. Walk outward through the tree, but never enter a node that holds more than the start. Any path through it would be spoiled.

A tree has exactly one path between two nodes. So if the search reaches a node with the start's value, that one path is good. Count it only when that node has the larger number, or each pair would count twice.

The picture below runs this on the fourth example. Blue shows the nodes each search enters.

<figure data-figure="search"></figure>

Nodes 3, 4 and 5 each walk the whole tree again. When all 30,000 nodes hold the same value, every search does that. This takes O(n²) time and O(n) space, which is too slow.

## Join nodes by value

Turn the question round. Instead of asking about one start at a time, ask about one value at a time.

Pick a limit and shut every node above it. The tree breaks into islands. Two nodes that hold the limit make a good path exactly when they share an island. The picture below shows a limit of 2, then 3.

<figure data-figure="islands"></figure>

Raising the limit only opens nodes, so islands only ever join. We never have to rebuild them. An edge opens when both its ends are open, so its limit is the bigger of its two values. Sort the edges by that limit and join them in order.

Each join puts two groups together. Any new good path must cross that edge, from one group to the other. If `in_a` nodes hold the limit on one side and `in_b` on the other, that adds `in_a × in_b` paths.

Watch the two counts in the picture below. A row adds paths only when both are above zero.

<figure data-figure="joins"></figure>

Two things must be fast: finding a node's group and joining two groups. That is union-find. Each group has one root node, and each node points toward its root. The root also keeps a table with the group's count of each value.

### Why it's correct

Edges join in order of their limit, so nothing in either group is bigger than the limit. Every pair counted is good. A good pair is also counted once, at the join that first puts its two ends in one group. That join's limit is their own value: the path's edges at its two ends have that limit, and no edge on it has more.

The order matters. Joining the fourth example's edges as they are given returns 13, not 11. Node 6 is then already in the group when nodes 1 and 2 join it, so its blocked pairs count.

### Cost

Sorting the edges takes O(n log n). Each join moves the smaller table into the larger one, so all the joins together move about n log n entries. In C++ each move costs another log n, because its table is a sorted map. The total is at most O(n log² n) time. The tables never hold more than `n` entries between them, so the space is O(n).
