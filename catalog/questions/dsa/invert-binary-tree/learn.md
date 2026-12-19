## Pattern

A depth-first walk of a tree that does a node's own work after both its subtrees are done (post-order).

## Key insight

A mirrored tree is its top node with its two sides swapped and each side mirrored. Mirror both sides first, then one swap at the node finishes it, because a swap moves each side whole.

## Questions that lead there

1. Show `question`. Which nodes have children that must trade places?
2. Show `top-only` up to the top swap. Is the tree mirrored now? Then show the mirror. Which nodes are still in the old order?
3. What does the swap at the top do to the order inside each side?
4. So what has to be true of each side, for one swap at the top to finish the job?
5. Each side is a smaller tree. How would you mirror it, and where does that stop?
6. Could you build the mirrored tree as a new tree, leaving the old one alone? What does that cost in memory?
7. To reuse the old nodes, in what order should a node mirror its sides and swap them? Show `swap-up`, then step through it.
8. When node 2 swaps, what is already true of its two children?
9. How many times does each node swap, and how deep can the calls go?

## Traps

- **Swapping only at the top.** Ask what the top swap does inside each side. Let them run `uneven-shape`.
- **Skipping a lone child.** Ask where a single child should end up. Let them run `left-only`.
- **Overwriting before reading.** If they write `root.left = invert(root.right)` before reading the old left child, ask what the second line now reads. Both sides become the same subtree.
- **Crashing on the empty tree.** Ask what the code does before it checks for a root. Let them run `empty-tree`.

## Prerequisites

- Binary trees: nodes, left and right children.
- Recursion: a function that calls itself on a smaller input and stops at an empty one.
