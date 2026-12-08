## Pattern

Bottom-up over a tree: each node reports one number to its parent, and the answer is built from the numbers that meet at a node.

## Key insight

Each path has a highest node. The best path through a node uses its two longest branches down, so every node can be checked once, from the bottom up.

## Questions that lead there

1. Does the longest path always pass through the root?
2. Pick any node. Which path through it would be the longest?
3. What does a node have to know about its children to find that path?
4. What should a node tell its parent, so the parent can use it?
5. How many nodes do you have to check to cover every path?

## Traps

- **Measuring from the root.** Ask: "Could the best path avoid the root?" Let them run `trap-root-off-path`.
- **Only the first two children.** Ask which two children should be combined. Let them run `trap-first-two-children`.
- **Counting nodes.** Ask how many edges a single node has. Let them run `edge-single-node`.

## Prerequisites

- Depth-first walks over a tree.
- Thinking about what a node should report to its parent.
