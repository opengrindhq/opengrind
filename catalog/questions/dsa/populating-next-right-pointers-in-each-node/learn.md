## Pattern

Work one depth at a time, using the links already set on one depth to link the depth below it.

## Key insight

A linked depth is already a list of its nodes in order. Walk it, and each node can link its own two children, then link its right child to the left child of the node on its right.

## Questions that lead there

1. Show `question`. Which nodes need a link, and which keep `null`?
2. What is the simplest way to see one whole depth in order? Show `level-lists`, then step through it.
3. How long does that list get on the bottom depth of a tree with n nodes?
4. Once a depth is linked, how could you visit its nodes in order without the list?
5. Take two nodes side by side. Do they always share a parent? What are the two cases?
6. Standing on a node, how do you reach the node its right child must link to?
7. Which depth is linked before you start? Show `walk-links`, then step through it.
8. At node 1 in that picture, which link gets you to 12, and when was it set?
9. Which nodes never need a visit?
10. What breaks if each node links only its own two children? Show `siblings-only`, and step to its end: the walk is cut short.

## Traps

- **Linking only the children of the same parent.** Ask what 6 should link to in `cross-parent`. Let them run it, then show the picture from question 10.
- **Linking the right child to the next parent itself.** Ask which depth that link lands on. Let them run `cross-parent`.
- **Going down before the whole depth is walked.** Ask who links the nodes under the right half of the tree. Let them run `fifteen-ordered`.
- **Reading a child of nothing.** The last node on a depth has no node on its right. Ask what the code does there. Let them run `three-negative`.

## Prerequisites

- Breadth-first search of a tree, one depth at a time.
- Following `next` through a linked list.
