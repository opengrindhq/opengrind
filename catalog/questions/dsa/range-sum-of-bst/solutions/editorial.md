## Collect every value, then add

The values in range can be anywhere in the tree, and a node out of range can have them under it. So the plain way is to look at every node.

Walk the whole tree and write each value in a list. The walk keeps a stack, a pile where the last node put on is the first taken off. It holds the nodes still to visit. When the stack is empty, add up the values from `low` to `high`, both ends included.

The picture below walks the fourth example, where the range is 22 to 35. Watch the right side of the root: three visits, and not one value in range.

<figure data-figure="collect-all"></figure>

It is correct, because no node is skipped. It takes O(n) time, one visit per node, and O(n) space for the list. But it never uses the order of the tree.

## Walk the tree and skip what cannot match

In a search tree, a node's left side holds only smaller values and its right side only larger ones. So one comparison can rule out a whole side.

Take the root, 50, when `high` is 35. Everything on its right is larger than 50, so it is out of range too. We can skip that side without looking inside it. The left side holds smaller values, and some of those may be in range.

That gives two rules at each node:

- Visit the left child only when the node's value is larger than `low`.
- Visit the right child only when the node's value is smaller than `high`.

Adding is a separate question. A node's value is added when it is in range, both ends included. We don't need a list, only a running total.

The picture below runs this on the same tree. Watch the crosses: each one is a node the walk never visits. Six visits do the work that took eleven.

<figure data-figure="skip-sides"></figure>

Skipping parts of a search that can't hold an answer is called pruning.

### Why nothing is missed

A side is skipped only when all of its values are smaller than `low` or all are larger than `high`. So no skipped node could have been added. Every other child is visited, and every value in range is checked.

The near-miss is to give up on a node's whole subtree because the node itself is out of range. In the picture, that stops at the root and returns 0. On `trap-blocked-parent`, the root 10 is smaller than `low`, but 12 sits further down on its right. The answer is 12, and the near-miss returns 0.

The ends matter too. On `low-equals-high` both are 6, and only the node 6 counts. Comparing with `<` in place of `<=` returns 0.

### Cost

Each node is visited at most once, so the time is O(n) in the worst case, when every value is in range. With a narrow range it is far less. The walk visits the nodes in range, and at most two others on each level: one just outside each end of the range.

The stack holds at most about one waiting node per level. That is O(h) space, where h is the height of the tree: about log n on a balanced tree. On one long chain, h is n. Recursion could overflow the call stack there. Our own stack doesn't.
