## Pattern

Compute a value for each node from the values of its children, while passing the best answer seen so far up the tree.

## Key insight

A path that bends at a node uses the two deepest sides below it. Those side heights are exactly what the children already return to their parent, so the best answer can be updated for free during one walk.

## Questions that lead there

1. What does the longest path look like? Does it always go through the root?
2. If you know the tallest branch below each child, how long is the path that bends at a node?
3. What does a node need to report to its parent?
4. What happens to the answer for an empty side?
5. Why is measuring the sides again at each node wasteful?

## Traps

- **Assuming the path passes through the root.** Let them run `off-root-trap`.
- **Measuring depth from the root.** Ask whether two leaves below the root can form a longer path. Let them run `off-root-trap`.
- **Counting nodes instead of edges.** Let them run `single` and see that one node gives 0.

## Prerequisites

- Recursion over a binary tree.
- Returning a value up from a recursive call and keeping a running best.
