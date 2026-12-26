## Add up both sides at every node

A node's new value depends on everything below it, not only on its two children. And changing one node can spoil a value that another node still has to read.

So take the rule at its word, from the top down. At each node, walk the whole left side and add it up. Do the same on the right. Set the node to the two totals added together, then move on to its children.

The picture below does this on the first example. Watch the bottom row: those nodes are added up more than once.

<figure data-figure="both-sides"></figure>

This is correct because of the direction. When a node is set, only nodes above it or beside it have changed. Everything below it still holds its original value. Go the other way, and this method breaks. The leaves become 0 first, so node 2 then adds 0 and 0 and gets 0, not 9.

**Time** is O(n × h), where h is the height of the tree, because a value is added once for every node above it. A chain of 10,000 nodes makes about 50 million additions. On a balanced tree, h is only about log n.

**Space** is O(h), for the calls still open.

### The shortcut that fails

It is tempting to add only the two children's values. The picture below tries it on the same tree. Watch what the root never reads.

<figure data-figure="children-only"></figure>

## Totals on the way back up

Adding up the root's left side passes through every smaller subtree inside it. The first method throws those smaller totals away. Keep them, and nothing has to be added twice.

A subtree's total is its top node's original value plus the totals of its two sides. So if each child hands up its total, the parent needs nothing else. Once both its children are done, each call does three things:

1. It works out the new value: the left total plus the right total.
2. It works out its own total: the node's original value plus both totals.
3. It sets the node to the new value, and returns the total.

A missing child returns 0, the sum of an empty side.

The picture below runs it on the same tree. Watch the total beside each node. Its parent reads that number and looks no deeper.

<figure data-figure="hand-up"></figure>

Handling both children before their parent is called a post-order walk, a kind of depth-first search.

### Why it is correct

A leaf's total is its own value, which is right. Every other node adds its original value to two totals that are already right, so its total is right too. Each new value is the two sides' totals added together, which is the rule itself. The values below have changed by then, but the parent reads totals, not values.

### The traps

- The node's new value and the total it returns are different numbers. Return the new value, and every leaf hands up 0, so every node of `example-1` becomes 0.
- Overwrite the node before saving its original value, and that value never reaches the parent.
- Both sides count. Adding only the left side gives 0 for the root of `right-only-child`, where the answer is 9.

### Cost

**Time** is O(n). Each node is visited once, with constant work.

**Space** is O(h) for the open calls. That is O(n) on a chain and about log n on a balanced tree.
