## Decide each node by the search order

A node out of range must go, but some of the nodes under it may have to stay. So we can't cut it off with everything below it.

We could write down every value in range, each node before the nodes under it, and insert them one by one into a new tree. That works, but it looks at every node, even in parts of the tree where nothing can stay. It never uses the order of the tree.

### One look settles a whole side

In a search tree, everything on a node's left is smaller than it, and everything on its right is larger. So a node out of range rules out one of its sides as well:

- **Below `low`:** its left side is smaller still, so all of it goes. Only the right side can hold values in range.
- **Above `high`:** its right side is larger still, so all of it goes. Only the left side can hold values in range.
- **In range:** the node stays, and either side may hold more to keep. Trim both.

The picture below walks the fourth example, keeping 5 to 10. Watch what one look at 2, and one look at 12, crosses out.

<figure data-figure="rule-out"></figure>

### Putting the tree back together

Whichever side we go to, the task there is the same one, on a smaller tree. So one function can do it all by calling itself, which is called recursion. Each call hands back the top node of what is left of its part, or an empty tree.

- A node that goes hands back what its one remaining side gave.
- A node that stays stores what its two sides gave as its new children, then hands back itself.

The next picture shows the same calls in the order they finish. Watch 6 pass up through 4 and 2, both of which go, until 8 stores it.

<figure data-figure="hand-back"></figure>

### Why it is correct

A side is skipped only when every value in it is out of range, so no node that should stay is lost. Every other node gets its own check, so no node that should go is kept. A node only ever moves up into the place of a node above it, on the same side of everything that stays. So the search order holds, and no two nodes swap places.

The tempting mistake is to drop a node together with everything under it. The picture below runs that on the same tree.

<figure data-figure="lost-nodes"></figure>

The opposite mistake is to move a child up without checking it. In the same example, 4 would take the place of 2, and 4 is out of range too. That is why a node that goes hands back its *trimmed* side.

### Cost

Each node is looked at once at most, with constant work, so the time is O(n). The worst case is when nothing is skipped. The calls waiting for an answer form one path down the tree. So the space is O(h), where h is the height of the tree. For a tree that is one long chain, h is n.
