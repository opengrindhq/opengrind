## Visit every node

The smallest value is easy to find: it is at the root. The next one up can be anywhere, because the smallest value may repeat many times on the way down to it.

So the answer is the smallest value that is bigger than the root's. The plain way is to look at every node. Keep the best value found so far in `second`, starting at -1 for "none found yet". A node changes `second` when its value is bigger than the root's, and either `second` is still -1 or the value is smaller than `second`.

The walk keeps a stack, a pile where the last node put on is the first taken off. It holds the nodes still to visit.

The picture below walks the fourth example. Watch what happens after 5 is found: its children, 8 and 5, are visited too, and neither changes anything.

<figure data-figure="visit-all"></figure>

This is correct, because no node is skipped. It takes O(n) time, one visit per node. But it never uses the rule about parents and children.

## Walk down, stop at larger values

Every parent holds the smaller of its two children. So neither child is smaller than the parent, and neither are their children, all the way down. Nothing below a node is smaller than the node itself.

That tells us what to do at each node:

- **It holds the smallest value.** It isn't the answer, but a bigger value may sit below it. Go on to its children.
- **It holds a bigger value.** It may be the answer, so compare it with `second`. Nothing below it can be smaller, so stop there.

The picture below runs this on the same tree. Watch the crosses: each one is a node the walk never visits. Seven visits are enough, where the first walk made eleven.

<figure data-figure="stop-at-bigger"></figure>

Leaving out parts of a search that can't improve the answer is called pruning.

### Why nothing is missed

A node is skipped only when a node above it holds a bigger value than the root. That value was already compared with `second`, and the skipped one is at least as big. So skipping it never changes the answer.

Stopping at a bigger value ends that path, not the whole walk. In the picture, the walk meets 5 first, but the answer is 3. Returning the first bigger value gives 5.

Looking only at the root's two children fails too. On `equal-children-deeper`, the root and both its children hold 2. That idea returns -1, but a 5 sits one level further down.

Starting `second` at the largest 32-bit integer, 2147483647, looks tidier than -1. But a node may hold that value. On `value-limits-pair` it is the answer, and code that reads it as "none found" returns -1. No node can hold -1, so -1 is a safe start.

### Cost

Each node is visited at most once, so the time is O(n) in the worst case. That happens when every node holds the smallest value. When bigger values sit near the root, the walk is much shorter.

The stack holds at most about one waiting node per level. That is O(h) space, where h is the height of the tree. The height is about log n on a balanced tree. On a tree that leans to one side it grows to about n / 2.
