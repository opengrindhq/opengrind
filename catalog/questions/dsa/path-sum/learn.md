## Pattern

Depth-first search that hands each child what is left of the target, and checks it only at a leaf.

## Key insight

A child needs one number from above: the target minus the values on the path so far. At a leaf the path is complete, and it matches when that number is exactly zero.

## Questions that lead there

1. Show `question`. Which nodes can end a path here?
2. How would you check one leaf with no cleverness at all? Show `climb`, then step through it.
3. Which values were added twice, and why?
4. If you go down from the root instead, what does a node need to know about the nodes above it?
5. The target is 7 and the root holds 4. How much is left for the rest of the path?
6. What do you hand to the child 3, and what to the child 5?
7. Show `carry`, then step through it. At 3 nothing is left. Why is the answer not true yet?
8. At 5 the leftover is below zero. Can a path through it still match?
9. When is the answer false? What has been checked by then?

## Traps

- **Checking a node that has children.** Ask: "Does a path end there?" Let them run `any-node-trap`.
- **Taking a node with one child for a leaf.** Ask which side is empty, and where the path goes on. Let them run `single-child-trap`.
- **Giving up below zero.** Ask what a negative value does to the leftover. Let them run `negative-hit`.
- **Forgetting the empty tree.** Ask how many paths it has. Let them run `empty-tree-zero`.

## Prerequisites

- Binary trees: root, children, leaves.
- Visiting every node of a tree, with recursion or a stack.
- Subtracting negative numbers.
