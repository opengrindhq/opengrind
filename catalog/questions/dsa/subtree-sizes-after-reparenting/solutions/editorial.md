## Climb for each node, then count up for each node

Two things are asked here. First, who is each node's new parent? Then, how many nodes end up under each one?

The plain way answers both by climbing. To find a new parent, start at the node and go up the original tree until a node has the same letter. If the climb runs past the root, the node keeps its parent.

The picture below does this on the fourth example. Watch where each climb stops, and note that the tree itself never changes.

<figure data-figure="climb"></figure>

Now hang every node from its new parent. A node counts in its own subtree and in the subtree of every node above it. So each node climbs once more, in the final tree, and adds one at every stop.

<figure data-figure="count-again"></figure>

Both parts are correct, but a climb can be as long as the tree is deep. Take a path of 100,000 nodes whose letters switch between a and b. The second part alone makes about 2.5 billion additions. The time is O(n × depth), up to O(n²), and the space is O(n).

## Latest node per letter on the path

Nodes close together climb through the same ancestors. One walk of the tree can remember them for everyone.

### Find every new parent in one walk

Walk the tree depth-first: go down one branch to its end, come back, then take the next. At any moment, the nodes entered and not yet left are the path from the root to here. Those are exactly the current node's ancestors.

**Of all the nodes on the path with one letter, only the deepest can be the closest match.** So keep one cell for each letter, holding the latest node on the path with that letter. A node reads its own letter's cell to find its new parent, then writes itself there.

A node's entry must not outlive its place on the path. So when the walk leaves a node, it puts back the value that node replaced.

In the picture below, watch cell b. Node 4 finds node 5 in it. Node 1 must not, because node 5 is on another branch.

<figure data-figure="one-walk"></figure>

The code keeps its own stack, a pile of nodes still to visit, because recursion can run out of calls on a path of 100,000 nodes. Under a node's children it pushes `~v`, which is always negative. When that comes off the pile, all the children are done and the walk leaves `v`.

### Add up the sizes

A node's final size is 1 plus the sizes of the nodes that hang from it. Those must be finished first.

The walk already gives a safe order. A new parent is always an original ancestor, so the walk entered it before the node. Read that order backwards, and every node comes before its new parent.

<figure data-figure="add-up"></figure>

### Near misses

**Adding along the original parents.** The new parents are found, then forgotten. The picture below runs this on `parent = [-1, 0, 1]` with `s = "aba"`, where the answer is `[3, 1, 1]`.

<figure data-figure="old-parents"></figure>

**Not putting the old value back.** In the fourth example, node 1 then finds node 5 and moves under it. Emptying the cell is wrong too: a match higher on the path would be lost.

**Moving nodes as you go.** In the fourth example, node 2 moves before node 4 climbs. Node 4 then goes from node 2 straight to the root and never meets node 5. Every climb must use the original tree.

**Adding in number order.** In the fourth example, node 5 is above node 4. Going from the biggest number down, node 5 passes its size on before node 4 has been added. The root ends with 5 instead of 6.

### Cost

The walk enters and leaves each node once, with one cell read and written each time. The second pass makes at most one addition for each node. That is O(n) time. The lists take O(n) space, and the letters need only 26 cells.
