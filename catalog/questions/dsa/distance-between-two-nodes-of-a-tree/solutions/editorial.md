## Record each parent, then climb from both nodes

A tree links down, from a node to its children. The path from `a` to `b` has to go up first, and no node knows the way up.

The plain way is to search for it. To take one step up, search the tree from the root until you find the parent. That works, but every step up starts a new search. On a chain of 100,000 nodes, climbing from the bottom reads about 5 billion nodes.

Those searches read the same nodes again and again. **One walk over the tree can record every parent, and then each step up is one look.** That turns O(n²) work into O(n).

### Record the parents

Visit every node once, from the root, and record it as the parent of its children. The picture below does this for the first example. Watch the blue spread: a blue node can now find the way up.

<figure data-figure="record-parents"></figure>

### Climb from both ends

Climb from `a` to the root. Mark every node on the way with its number of steps from `a`, and mark `a` itself with 0. Then climb from `b`, counting steps, and stop at the first marked node. That is the meeting point. Its mark plus the steps from `b` is the distance.

<figure data-figure="two-climbs"></figure>

### Why not add the two depths?

A node's depth is its number of edges below the root. In the first example, adding the two depths gives the right answer, because the path passes through the root. The next picture tries it on the second example, where `a` and `b` have the same parent.

<figure data-figure="depth-sum"></figure>

The path turns before it reaches the root, so the sum is too large. The two climbs get this right, because the climb from `b` stops at the first mark. Watch it stop at 2, although 1 is marked as well.

<figure data-figure="meet-lower"></figure>

### Why it is correct

The marked nodes are `a` and every node above it. We check `b` first, then the nodes above it, one at a time. So the first marked node is the lowest one that has both `a` and `b` beneath it, or is one of them. Its usual name is the lowest common ancestor.

Every path from `a` to `b` must pass through that node. Below it, `a` and `b` are in separate branches, and the only way out of a branch is up. Each climb takes the only way there, so no path is shorter.

One node can be above the other. In `parent-child`, `a` is the parent of `b`, so the climb from `b` runs into `a`, marked 0. In `ancestor-second`, `b` is above `a`, so `b` is already marked and the second climb takes no steps. If `a` equals `b`, both counts are 0.

### Cost

The walk visits each of the n nodes once. Each climb visits a node at most once, because it only goes up. That is O(n) time. The parents, the marks and the line of nodes to visit take O(n) space.

The walk uses a line of nodes, not recursion. A tree can be a chain of 100,000 nodes, and recursion that deep can overflow a small call stack.
