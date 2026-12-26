## Hand each node the two values above it

A triplet is three nodes in a line, one under the other. The hard part is that a node knows its children but not the nodes above it.

The slow way is to take each node in turn and search for it from the root, to find its parent and grandparent. One search can look at every node. A tree of 100,000 nodes can be a single chain, and then the searches take about 5 billion steps in all.

But each search only finds again what we already passed on the way down. So don't search: hand the values down.

Start by naming a triplet by its last node. A node has one parent and one grandparent at most, so it is the last node of at most one triplet. Count the last nodes, and every triplet is counted exactly once.

Now walk the tree from the root. Each node waits on a stack with three things: its depth, its grandparent's value and its parent's value. When a node comes off, its own parent becomes the grandparent of its children, and the node itself becomes their parent. So it hands its children those two values.

The picture below runs this with `x = 6`. Watch the two values the 4 hands to the 5.

<figure data-figure="carry"></figure>

This is a depth-first traversal that carries two values.

### Why it's correct

The root starts with two zeros, which stand for missing nodes. After two steps down, both have been replaced by real values. So at depth 2 or more, the two values are the node's grandparent and parent. The walk reaches every node once, so it checks every triplet once.

The depth check matters, because a stand-in 0 still gives a sum. On `lone-negative`, a single node of -4 with `x = -5`, that sum is greater than `x`. Without the depth check the code returns 1. The answer is 0.

The sum must be strictly greater than `x`. On `exact-threshold`, the chain 1, 2, 3 with `x = 6`, using "at least" returns 1. The answer is 0.

### Two shortcuts that fail

The first adds only a parent and its child. Here it is on the same tree. Watch the pair 3 and 4.

<figure data-figure="pairs"></figure>

The second looks for triplets only at the leaves, the nodes with no children. Watch the 3 in this chain.

<figure data-figure="leaves-only"></figure>

A triplet can end anywhere from depth 2 down, so every such node must be asked.

### Cost

Each node goes on the stack once and comes off once, with one sum. So the time is O(n), where `n` is the number of nodes. The stack holds at most about one waiting node for each level, so the space is O(h), where `h` is the height of the tree. On a single chain, recursion would go 100,000 calls deep. The explicit stack avoids that.
