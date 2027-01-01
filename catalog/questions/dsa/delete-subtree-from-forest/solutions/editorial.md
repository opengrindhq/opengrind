## Climb up from every node

Deleting goes downward, from a node to its children and then to theirs. But the input points upward: it gives each node's parent.

So start with a question the input can answer. Is node `i` somewhere below the target? Climb from `i` to its parent, then to that node's parent, and so on. If the climb meets the target, node `i` goes. If it runs out at a root first, node `i` stays.

The picture below asks this for every node of the last example. Watch the blue nodes: nodes 4 and 5 are looked at on more than one climb.

<figure data-figure="climb"></figure>

This is correct, because a node is deleted exactly when the target is that node or one of the nodes above it. The check has to start at the node itself. Start at its parent and the target survives, as on `example-2`.

Each climb can be as long as the tree is deep, so the time is O(n × depth). In one chain of 100,000 nodes, with the last one as the target, the climbs add up to about 5 billion looks. Nothing is stored besides the answer, so the extra space is O(1).

## List the children, then walk down from the target

The climbs repeat work because each one starts from zero. Going down from the target would visit only the nodes that must go. For that, we need the children of a node, not its parent.

One pass over `parents` gives them. Node `i` belongs in the list of `parents[i]`, and a root belongs in no list. The picture below fills the lists. Node 1 is read before its parent 5, and that does no harm.

<figure data-figure="group"></figure>

Now walk down. Keep a pile of nodes still to remove, starting with the target. Take one off, mark it removed, and put its children on. Stop when the pile is empty.

The picture below runs this on the same example. Watch the nodes outside the target's branch: the walk never touches them.

<figure data-figure="walk"></figure>

A pile where the last one in is the first one out is called a stack. Going down one branch before coming back for the next is a depth-first search. Here the order of removing doesn't matter, so a queue works too.

At the end, go through the nodes from `0` to `n - 1` and keep those not marked. They come out in increasing order, so there is no sorting to do.

### Why it's correct

A node goes on the stack only when its parent is removed, so nothing is removed by mistake. Every node on the stack is taken off in the end, and its children are added then. So the walk reaches every level below the target. Each node has one parent, so it is added at most once.

Two shortcuts fail:

- **Removing only the direct children.** On `trap-grandchildren`, nodes 3 and 4 survive.
- **One pass that deletes a node when its parent is already deleted.** It needs every parent to come before its children. On `child-before-parent`, node 0 is read before its parent, node 1, so it survives.

The walk can also be a function that calls itself for each child. But one call stays open for each level, and a chain can be 100,000 levels deep. Plain Python stops at about 1,000 open calls. The stack in the code above has no such limit.

### Cost

Listing the children reads each entry once. The walk takes each removed node once, and the last pass reads each mark once. So the time is O(n). The lists of children, the marks and the stack take O(n) space.
