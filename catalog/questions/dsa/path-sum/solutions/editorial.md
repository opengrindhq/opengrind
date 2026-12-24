## Climb from each leaf

A path must run all the way from the root to a leaf. The hard part is that paths share their upper nodes, and a node can't tell which leaf you are heading for.

The direct way is to add up each path on its own. Walk the tree once to note every node's parent and collect the leaves. Then climb from each leaf to the root, adding the values. If one total equals the target, the answer is true.

The picture below does this on the fourth example. Orange marks a value that has been added before.

<figure data-figure="climb"></figure>

This is correct, because every path ends at one leaf and every leaf gets its own sum. But leaves that share the top of the tree add the same values again.

With `n` nodes and a tree of height `h`, that is O(n × h) time in the worst case. A tree of 5,000 nodes can have a long spine with a leaf at every level, and then the climbs take about 3 million additions. The parents take O(n) space.

## Carry the leftover down

Go the other way, from the root down. Then the shared part is worked out once. A node hands its children one number, and they need nothing else about the nodes above.

That number is the leftover: the target minus the values on the path so far. Stepping to a child takes the child's value away from it. At a leaf the path is complete, so there is one question left: is the leftover exactly zero?

The picture below runs it on the same tree. The stack holds the nodes still waiting, each with its own leftover. Watch what happens at 3 and at 5.

<figure data-figure="carry"></figure>

Following one branch to its end before the next is depth-first search.

### Why it's correct

Every node waits with its own leftover, so one branch never changes another's. If no leaf matches, every node is taken once, so every leaf is checked. If one does, its values add up to exactly the target.

Three slips break this:

- **Checking a node that has children.** On `any-node-trap`, a root of 5 with one child of 5 and target 5, the root alone matches. The only path adds up to 10, so the answer is false.
- **Taking a node with one child for a leaf.** On `single-child-trap`, a root of 1 with a left child of 2 and target 1, the path must go on to 2. A leaf has no child on either side.
- **Giving up when the leftover falls below zero.** Values can be negative. On `negative-hit`, the leftover goes from -5 at the start to -2 at the root, and reaches 0 at the leaf -2.

An empty tree has no leaf, so the answer is false even when the target is 0.

### Cost

Each node is taken off the stack at most once, with constant work. That is O(n) time.

The stack holds at most one waiting node for each level, plus the one coming next. That is O(h) space, or O(n) when the tree is one long spine with a leaf beside every level. Because the stack is our own, a chain of 5,000 nodes can't run out of recursion.
