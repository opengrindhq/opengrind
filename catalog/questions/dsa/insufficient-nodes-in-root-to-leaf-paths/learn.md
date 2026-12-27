## Pattern

A post-order walk of a tree: totals are carried down from the root, then every node is judged after its children.

## Key insight

Every path through a node with children also runs through one of those children. So a leaf is judged by its path's total, and any other node stays exactly when at least one child stays.

## Questions that lead there

1. Show `question`. List the paths from the root to a leaf. What does each one total?
2. Which of those paths run through the 7? And through the -3? So which of the two stays?
3. What is the simplest way to judge one node? What does it cost to do that for every node in a line of 5,000?
4. Which nodes can you judge from a single total? Why only those?
5. Take a node whose children are already judged. What do you need to know to judge it?
6. How do you get the total of every leaf? Show `list-totals`, then step through it. Where does each child's total come from?
7. In that list, where is a node compared with its parent? So which way should you read it?
8. Show `settle`, then step through it. Why does the 7 go when its own total is 12?
9. Why does the -3 stay when its own total is only 2?
10. What goes wrong if a low total so far is enough to remove a node? Show `own-total`, and ask which paths were lost.
11. What do you return when the root itself goes?

## Traps

- **Judging a node by its own total.** Ask whether values further down could still lift the path. Let them run `mixed-signs`.
- **Cutting the links, then asking whether the node is a leaf.** A node that has lost its children looks like one. Ask which nodes were leaves in the given tree. Let them run `example-4`.
- **Treating one missing child as the end of a path.** Ask whether a node with one child is a leaf. Let them run `example-4`.
- **Removing a leaf that meets the limit exactly.** Ask what "strictly less" means here. Let them run `exact-limit`.
- **Returning the root whatever happens.** The root can go too. Let them run `lone-dropped`.

## Prerequisites

- Binary tree nodes with a left and a right child, either of which may be missing.
- What a leaf is: a node with no children at all.
- A stack, for walking a tree without recursion.
