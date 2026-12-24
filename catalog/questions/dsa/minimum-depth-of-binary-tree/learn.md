## Pattern

Check the tree from the top, finishing each level before the next. This is breadth-first search. The first leaf it meets ends the walk.

## Key insight

When a whole level has been checked before the next one starts, no leaf can be nearer than the first one met. A leaf has no children at all, so a node with one child never ends a path.

## Questions that lead there

1. Show `question`. Which nodes are leaves here? Is node 3 one of them?
2. Suppose you know the minimum depth of each side of a node. How do you get the node's own?
3. What if one side is missing? Show `missing-side`, then step through it. Why is the root's count wrong?
4. So what should a node with one child do? Show `nearest-leaf`, then step through it. Which side does node 12 take, and why?
5. How many nodes did that visit? Suppose a leaf sat right below the root. Would you still need the rest?
6. Suppose you go down one branch and stop at its first leaf. Is that leaf always the nearest?
7. In which order could you check the nodes, so that the first leaf you meet can't be beaten?
8. You hold the nodes of one level. How do you get the next level from them?
9. Show `first-leaf`, then step through it. Why is it safe to stop at node 5? Which nodes were never checked?

## Traps

- **Counting a missing side as 0.** Ask what a path can end at. Let them run `one-child-trap`: it returns 1 instead of 2.
- **Stopping at a node with one child.** Ask whether both children must be missing, or only one. Let them run `right-chain-short`: it returns 1 instead of 3.
- **Stopping at the first leaf down one branch.** Ask whether the other side could have a nearer one. Let them run `uneven-branches`: going left first returns 4 instead of 2.
- **Taking the deepest leaf.** Ask whether we want the shortest path or the longest. Let them run `uneven-branches`: it returns 4 instead of 2.
- **Starting the count at 1 and adding 1 for the root's level.** Ask what a tree with one node should return. Let them run `single-node`: it returns 2 instead of 1.
- **Recursing down a long chain.** Ask how many calls are open at the bottom of 100,000 nodes in a row. Our runner allows a very deep call stack, so `long-chain` may still pass. Many other machines would overflow.

## Prerequisites

- Binary trees: a node, its left and right children, and a leaf.
- Recursion on a tree, where each child's answer is ready before its parent's.
- A list that holds one level and is replaced by the next.
