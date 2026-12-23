## Search, then splice the node out

Finding the node is the easy part. The hard part is the hole it leaves: whatever was below it needs a parent, and the values must stay in search order.

### One child, or none

The order of the values finds the node. Compare the key with the current value. If the key is smaller, it can only be on the left, so go left. If it is larger, go right. Each comparison skips one whole side.

If the node has only one child, that child moves up into its place, with everything below it. The picture below removes 12, whose only child is 14. Watch the last step: 14 lands under 16, where 12 was.

<figure data-figure="one-child"></figure>

The code does this with one line for each side. With nothing on the left, it returns the right child. With nothing on the right, it returns the left child. A leaf, a node with no children, needs no case of its own: its right child is empty, so empty takes its place.

What a call returns is the new top of its part of the tree. The caller stores it: `root.left = delete_node(root.left, key)`. That is how 16 gets its new child.

### Two children

Now remove 10, at the top of the same tree. Both its children need a parent, and only one node can stand in its place.

A new value there must be larger than the whole left side and smaller than the rest of the right side. The next value after 10 in sorted order is both. It is called the in-order successor. It is always the smallest value on the right side.

<figure data-figure="next-larger"></figure>

To find it, go right once, then left until there is no left child. Copy its value into the node being removed. That value is now in the tree twice, so delete it from the right side with the same function. The successor has no left child, so the second delete is the easy case from before.

<figure data-figure="two-children"></figure>

### When the key isn't there

The search then reaches an empty place. That call returns empty, which is what was there already. Each call above stores the same child it had, so nothing changes. The picture below looks for 6 in the second example.

<figure data-figure="no-key"></figure>

### Why it stays a search tree

A child that moves up stays on the same side of every node above it, so its order with them holds. In the two-child case, the successor is larger than the whole left side, and smaller than everything else on the right.

Two near-misses break this. The first replaces a node that has two children with its left child. On `keeps-right-subtree`, removing 3 then loses the 5 on its right. The second copies the successor up and forgets the second delete. On `successor-copy`, 12 is then in the tree twice.

### Cost

Every step goes down one level. The search goes down to the node, the loop to its successor, and the second delete walks to that successor again. No level is visited more than twice, so the time is O(h), where h is the height of the tree. That is about log n on a balanced tree, and n on a tree that is one long chain. Each call waits for the one below it, so the recursion takes O(h) space.
