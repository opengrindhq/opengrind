A node has links down to its children, but no link up to its parent. So a node can't tell you whether it has a sibling. We call a node with no sibling **lonely**.

## Scan all parents

Start with the direct way. List all the nodes. For each one except the root, go through the list until you reach its parent. Then check the parent's two child slots, left and right. If one of them is empty, the node is lonely.

<figure data-figure="search"></figure>

This is correct, but look at the count of looks: 13 for a tree of six nodes. Each search may go through the whole list. That is O(n²) time, about 5 billion looks on a chain of 100,000 nodes. The list takes O(n) space.

## Check each node's children

The search exists only to get from a node up to its parent. But a walk over the tree visits every parent anyway. So decide about the children while you stand at the parent:

- both slots filled: the two children are siblings, so report neither;
- exactly one slot filled: that child is lonely, so report it;
- both slots empty: there is no child to decide about.

The walk keeps a stack, a pile where the last node put on comes off first. In the picture below, watch the colours appear below the orange node, never on it.

<figure data-figure="walk"></figure>

Going down one branch before coming back to the next is called a depth-first walk. The order doesn't matter here, so a level-by-level walk works just as well.

### Why it's correct

A sibling has the same parent, so it can only be in that parent's other slot. If the slot is empty, there is no sibling anywhere in the tree.

Every node except the root is in exactly one slot of one parent. The walk visits that parent once, so the node is decided once and never reported twice. The root is in no slot, so nothing reports it. Repeated values cause no trouble, because the check looks at slots, not values.

### Two shortcuts that fail

The first checks one side only: it reports a left child when the right slot is empty. On `right-skew`, `[1, null, 2, null, 3]`, it reports nothing.

<figure data-figure="left-side"></figure>

The second reports only leaves, the nodes with no children. But a lonely node can have children of its own. On `left-chain`, `[1, 2, null, 3, null, 4]`, it reports only the last node.

<figure data-figure="leaves"></figure>

### Cost

Each node goes on the stack once and comes off once, with two slots to check. So the time is O(n) for n nodes.

A left child waits on the stack while the walk goes through its sibling's side. At most about one node waits for each level, and a tree can have as many as n levels. So the space is O(n) at worst. The walk is a loop, so a chain of 100,000 nodes can't run out of call stack.
