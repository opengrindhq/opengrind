## Pattern

Binary search on a tree: compare with one node, then go to the only side that can hold the value.

## Key insight

In a binary search tree, one comparison rules out a whole side of a node. If the value is smaller, it can't be on the right. If it is larger, it can't be on the left. So one path from the root either finds the node or proves it is missing.

## Questions that lead there

1. Show `question`. What do you have to return: a value, or a node with everything below it?
2. How would you find the node in a tree with no order at all? Show `every-node`, then step through it.
3. Look at the nodes it checked on the right of the root. Could any of them have been 11? How do you know?
4. Compare the value with the root. Which side can you rule out, and why is every node there wrong?
5. What do you do at the child you go to? Show `one-side`, then step through it.
6. When you find the node, what do you have to do to return everything below it?
7. What if the child you need doesn't exist? Show `not-there`, then step through it.
8. Why does one empty place prove the value is nowhere in the tree?
9. How many nodes does the walk compare at most? What is that in a balanced tree, and in a chain?

## Traps

- **Swapping the sides.** Ask: "Which side of a node holds the smaller values?" Let them run `trap-direction`.
- **Returning the last node compared.** Ask: "The walk has run out of nodes. Did any of them match?" Let them run `trap-last-visited`.
- **Looking only at the root and its children.** Ask: "How far down can the node be?" Let them run `balanced-deep-hit`.
- **Reading the value of a missing child.** Ask: "What do you check before you compare?" Let them run `single-miss`.

## Prerequisites

- Binary trees: nodes, children, the root and subtrees.
- Search trees: smaller values on a node's left, larger ones on its right.
