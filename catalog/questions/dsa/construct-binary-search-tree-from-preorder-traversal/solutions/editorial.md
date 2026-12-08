## Insert one by one

Start with an empty tree and insert each value in the given order with the ordinary search tree insert. Every node comes after its ancestors in the listing, so each insert lands in the right place and the shape is rebuilt exactly.

Each insert costs the depth of the new node, so the total is O(n²) when the tree is a long chain and O(n log n) when it stays balanced. Space is O(n). With at most 100 values this is fast enough.

## Split by binary search

The root is the first value. The rest run in two blocks: the left subtree's values, all smaller than the root, then the right subtree's values, all larger. Binary search finds the first value above the root, which marks the split. Recurse on the block before it and the block after it.

Each node does one search, so the total is O(n log n), with O(n) space for the recursion. Let the search run to the very end of the block. Stopping one short misplaces the last value when the root has no right subtree.

## Walk with value limits

Keep one position in the listing. A subtree takes the next value only if it lies strictly between a low limit and a high limit. The root has no limits. The left subtree's high limit is its parent's value, and the right subtree's low limit is its parent's value.

When the next value is out of range, the subtree is empty and the position does not move. That value belongs to an ancestor's other side.

On `[20, 10, 5, 15, 30]`: 20 is the root. 10 fits below 20, so it is the left child. 5 fits below 10 and becomes its left child. 15 is above 10 but below 20, so it cannot sit under 5; it becomes 10's right child. 30 is above 20 and becomes the root's right child.

Each value is placed once, so the time is O(n) and the space is O(n) for the recursion.
