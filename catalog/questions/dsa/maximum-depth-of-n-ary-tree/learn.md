## Pattern

A walk that carries a value down the tree with each step, and keeps the best value seen.

## Key insight

A node's depth is known as soon as you reach it from its parent. So the answer is the largest depth over all nodes, and no path has to be counted twice.

## Questions that lead there

1. Pick one leaf. How many nodes are on the path from the root to it?
2. Is the answer the count for one leaf, or something about all of them?
3. Where does a node get its depth from? Could you pass it down while you walk, instead of counting up from the bottom?
4. Does a wide tree with many children go deeper than one with a single chain of the same size?
5. What should the answer be for a tree with no nodes at all?

## Traps

- **Following only the first child.** Ask what happens to a path that runs under the last child. Let them run `deep-last-child`.
- **Counting nodes instead of levels.** Ask whether a tree with many children on one level is deeper. Let them run `star`.
- **Empty tree.** Ask what depth an empty tree has. Let them run `no-nodes`.

## Prerequisites

- Walking a tree with a stack or recursion.
- Keeping a running best value.
