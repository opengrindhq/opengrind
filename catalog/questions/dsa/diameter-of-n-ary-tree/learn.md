## Pattern

Bottom-up over a tree: each node hands its parent one number, and the answer is built from the numbers that meet at a node.

## Key insight

Every path has one highest node. The longest path there uses that node's two longest branches down, so checking each node once, children first, covers every path.

## Questions that lead there

1. Show `question`. Which two nodes are farthest apart here, and does the path between them touch the root?
2. How would you find the longest path with no cleverness at all? Show `every-start`, then step through it.
3. How many visits is that for 10,000 nodes?
4. Look at one path. Which of its nodes is closest to the root? Show `highest-node`.
5. Fix that node. How many of its branches can one path go down, and which ones should it take?
6. A node may have many children. What do you need to remember while you go through them once? Show `keep-two`, then step through it.
7. What must a node know about each child, and which nodes should you handle first?
8. What should a node tell its own parent? Show `heights-up`, then step through it.
9. The last node handled is the root. Why isn't the root's own sum always the answer?

## Traps

- **Measuring from the root.** Ask: "Could the best path bend, or avoid the root?" Let them run `trap-root-off-path`.
- **Adding the first two children.** Ask which two children should be combined. Let them run `trap-first-two-children`.
- **Losing the old longest.** When a longer branch arrives, the old longest becomes the second longest. Let them run `trap-root-off-path`.
- **Handing up the whole sum.** Ask: "If the path goes on to the parent, how many branches of this node can it use?" Let them run `example-4`.
- **Counting nodes.** Ask how many edges a single node has. Let them run `edge-single-node`.

## Prerequisites

- Walking a tree with a list of nodes still to visit.
- The height of a node, counted in edges.
