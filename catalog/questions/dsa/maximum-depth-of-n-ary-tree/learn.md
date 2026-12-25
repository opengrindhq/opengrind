## Pattern

Depth-first search with a stack, where each waiting node carries its own depth.

## Key insight

A path to a child is the path to its parent plus one node, so a node's depth is known the moment it is reached. The largest depth of any node is the answer, and no path is counted twice.

## Questions that lead there

1. Show `question`. Pick one leaf. How many nodes are on the path from the root to it?
2. What if we always go to the first child and count? Show `first-child`, then step through it.
3. Which nodes did that walk never look at, and what was hiding there?
4. So we visit every node. Must we count each path again from the root? Show `depth-from-parent` up to the depths.
5. If you know a node's depth, what is the depth of each of its children?
6. Can the deepest node have a child? Now show the longest path. What is the answer, in terms of the depths?
7. The walk finishes one branch and jumps to another. How can it know the depth of the node it lands on?
8. Show `carry-depth`, then step through it. Before each step, ask which node is popped and what happens to best.
9. What should the answer be for a tree with no nodes at all?

## Traps

- **Following only the first child.** Ask what happens to a path that runs under the last child. Let them run `deep-last-child`.
- **Counting nodes instead of levels.** Ask whether a tree with many children on one level is deeper. Let them run `star`.
- **Starting the root at depth 0.** Ask how many nodes are on the path when the root is also the leaf. Let them run `lone-root`.
- **Forgetting the empty tree.** Ask what is on the stack when there is no root. Let them run `no-nodes`.

## Prerequisites

- A tree's root, children and leaves.
- A stack: the last item added is the first to leave.
- Keeping the best value seen so far.
