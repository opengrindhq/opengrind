## Pattern

Depth-first search from the root, carrying a count that grows only at the nodes still in the tree.

## Key insight

A deletion takes one node out of a path and keeps the others in order. So a node's new level is the number of nodes still there on its old path. That is its parent's count, plus one if the node itself is still there.

## Questions that lead there

1. Show `question`. Which nodes go, and where do the children of node 1 end up?
2. Show `moved-up` up to the path to one deep node. How many nodes on that path are still there?
3. Show the tree after the deletions. What is the new path to node 7, and how does it compare with the old one?
4. So do we have to move any node to know its new level? Show the last part.
5. How would you get the height with no cleverness at all? Show `climbs`, then step through it.
6. Which nodes did the climbs from node 3 and node 6 share? What does that cost on a chain of 100,000 nodes?
7. If you know the count of a parent, what do you need to know to get the count of its child?
8. Which node's count do you know from the start, and what is it?
9. Show `hand-down`, then step through it. Before each step, ask what count each child will get.
10. What does a deleted node hand to its own children, and why?

## Traps

- **Subtracting the deleted nodes from the old height.** Ask: "Does every deletion make the longest path shorter?" Let them run `off-path-leaf-trap`.
- **Adding one for a deleted node.** That returns the height before the deletions. Let them run `example-2`.
- **Stopping at a deleted node.** Ask: "Where did its children go?" Let them run `example-2`.
- **Taking the nodes in label order.** A parent can have a larger label, so its count is not ready. Let them run `unsorted-labels`.
- **Starting the root at zero.** Ask what the height of a lone root is. Let them run `lone-root`.
- **A function that calls itself for each child.** Ask how deep the calls go on a chain of 100,000 nodes.

## Prerequisites

- Trees given as a list of parents, and turning that into lists of children.
- Depth-first search with a stack.
