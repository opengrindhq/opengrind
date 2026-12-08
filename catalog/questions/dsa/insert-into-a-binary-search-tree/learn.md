## Pattern

Walk down a search tree by comparing at each node, and attach the new value where the walk ends.

## Key insight

A search tree tells you which side each value belongs on, at every node. A new value follows that same path down, and the first missing child is where it must go, as a leaf.

## Questions that lead there

1. Compare the new value with the root. Which side does it go to?
2. What do you do at the next node?
3. What happens when the child you need is missing?
4. After the new node is made, which pointer must be set to keep it in the tree?
5. What should happen when the tree has no nodes at all?
6. Why is a loop safer than recursion for a very deep tree?

## Traps

- **Not handling an empty tree.** Ask: "What should come back when there is no root?" Let them run `empty-root`.
- **Creating the new node and losing it.** Ask: "After the call returns, does the parent point to the new node?" Let them run `single-node-trap`.

## Prerequisites

- Binary trees: nodes, children and the root.
- The search property, and why it fixes where each value goes.
