## Copy each surviving tree from its top node

Start by recording every node's parent, so you can tell when a node lost its parent. A surviving node is the top of a new tree if it is the root of the whole tree or its parent was deleted. For each such node, copy the surviving part beneath it, and stop the copy whenever a deleted node is reached. Every survivor is copied exactly once, because each belongs to exactly one new tree.

This is linear, but it builds a new tree and a parent map, so it uses about twice the memory of the in-place method.

## Settle children first, then cut links in place (optimal)

Walk the tree with recursion. Before deciding about a node, recurse on its two children and take what they return as the new `left` and `right`. A child that was deleted returns nothing, so the link to it is cut.

Now the node decides. If it survives, return it. If it is deleted, its surviving children are each the root of a tree in the answer, so add them to the answer, and return nothing to its parent. At the end, the root's result is one more tree if the root survives.

Take example 1, with 10 at the top, 5 as its left child holding 3 and 7, and 20 as its right child holding 30. Node 5 is deleted:

- Node 3 has child 6, and survives. Node 7 survives. Neither is deleted, so both are returned to 5.
- Node 5 is deleted. Its surviving children 3 and 7 join the answer.
- Node 10 survives, its left is nothing, and its right is 20 with 30 under it.

The answer is the tree 10 with 20 and 30, the tree 3 with 6, and the tree 7. Time is O(n), one visit per node. Space is the recursion, O(h), plus the answer.
