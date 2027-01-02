## Walk the whole tree from every node

For one starting node, the roads to turn are easy to find. The hard part is that we need a count for every node, and each count looks at the whole tree.

Take one start. There are no cycles, so each node has only one route from it. Every road on that route must point away from the start. A road that points back toward the start blocks the trip, so it has to turn. The others can stay.

So walk out from the start over every road, whatever its arrow says, and count the ones that point back. To do that, store each road at both of its ends: `+1` for walking along it, `-1` for walking against it.

The picture below does this for each node of the first example. Watch which roads turn red, then compare the red roads of two joined nodes, such as 0 and 1.

<figure data-figure="every-start"></figure>

Each walk crosses all `n - 1` roads, and there are `n` walks. That is O(n²) time, about 10 billion crossings for 100,000 nodes. The neighbour lists and the current walk take O(n) space.

The waste is that joined nodes have almost the same red roads, yet every walk starts from nothing.

## Count at node 0, then pass the count along

Move the start from a node to its neighbour. Only the road between them was in front of you and is now behind you. Every other road is on the same side as before, so it still points toward you or away from you, just as it did.

**So one step to a neighbour changes the count by exactly 1.** Step along the arrow, and the road now points back at you: one more to turn. Step against the arrow, and it now points away: one fewer.

The picture below uses the third example. It steps along an arrow, from node 0 to node 1.

<figure data-figure="cross-along"></figure>

The next one steps against an arrow, from node 0 to node 3.

<figure data-figure="cross-against"></figure>

Now we need just one full count, and one small sum for every other node. Moving an answer from one root of a tree to the next like this is called **rerooting**.

### First pass: one count, and the order

Walk out from node 0 over every road, nearest nodes first (breadth-first search). `base` counts the roads that point back. For each new node, also keep three things: its parent, its change of `+1` or `-1`, and its place in the order of visits.

<figure data-figure="first-walk"></figure>

### Second pass: from parent to child

Node 0's answer is `base`. Go through the other nodes in the order of visits. With `p` as the parent of `child`:

`answer[child] = answer[p] + delta[child]`

In the picture below, `delta` is the label on each road. Node 4 shows why the order matters: it builds on node 3, which builds on node 0.

<figure data-figure="pass-along"></figure>

### Why it's correct

The roads that point back toward a start must all turn, and turning them is enough. So `base` is exact for node 0. Each step to a child changes one road's side and no other, so the child's count is exact too. Parents come first in the order, so this holds all the way down.

### Near misses

Adjusting only node 0's neighbours is not enough. Say the roads go from 0 to 1 and from 1 to 2. Node 2 is two steps away, so it needs 2. Copying node 1's count gives 1.

The parent's answer must also be ready. Going through the nodes as 0, 1, 2 and so on breaks this. With roads 2 to 0, 0 to 4, 1 to 2 and 3 to 0, node 1 hangs from node 2, whose answer is still 0. Node 1 then gets -1, but its answer is 1.

### Cost

The first pass looks at each road twice, once from each end. The second crosses each road once. That is O(n) time. The neighbour lists, parents, changes, order and answers take O(n) space. The walk uses a list and no recursion, so a chain of 100,000 nodes can't overflow the call stack.
