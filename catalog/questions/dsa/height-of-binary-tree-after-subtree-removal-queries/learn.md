## Pattern

Precompute heights and depths once, then answer each query from values shared along the path to the root.

## Key insight

After one subtree is removed, the deepest remaining node hangs off an ancestor of the removed node. So the answer for a node depends only on its ancestors, and that value can be passed down the tree once.

## Questions that lead there

1. If you remove one subtree, which nodes can be the deepest ones left?
2. Where does a remaining deepest node attach to the tree, relative to the removed node?
3. At one ancestor, what is the deepest node that stays, if the removed side is cut away?
4. How many queries are there, and how long is one walk from a node to the root?
5. Can the value at an ancestor be computed once and reused by every node below it?
6. What happens to the answer when the removed subtree holds the deepest node, and the other branch is short?

## Traps

- **Looking only at the parent.** Ask: "Can the deepest node hang off a higher ancestor?" Let them run `grand-branch`.
- **Dropping the height by one.** Ask: "How long is the next branch once the deepest one is cut?" Let them run `chain-with-branch`.

## Prerequisites

- Depth and height of a binary tree, and the difference between them.
- Breadth-first or depth-first traversal, and how a parent is visited before its children.
