## Pattern

Splitting an outline into parts, where each part has its own rule and its own walk of the tree.

## Key insight

A side keeps only nodes that have children, and the leaf walk keeps only nodes that have none. So three simple walks cover the boundary and never list a node twice. The right side is met top down, so it is held and added in reverse.

## Questions that lead there

1. Show `question`. Trace the boundary from the root. Which nodes are blue, green and orange, and which node below the root has no colour?
2. Could one rule pick out both the blue nodes and the green ones? What is different about them?
3. Take the left side alone. From a node on it, where do you go next? What if there is no left child? Show `left-side`, then step through it.
4. The walk reaches 2, which is a leaf. Why stop without adding it?
5. Now the leaves. Is it enough to read the lowest level? Look at 1.
6. In what order must you visit nodes so the leaves come out left to right? Show `leaves`, then step through it.
7. Should that walk start at the root? What happens when the root is the only node?
8. The right side is read bottom up, but a tree only links down. What can you do with the nodes as you meet them? Show `right-side`, then step through it.
9. How many times can one node be visited in all? So what is the time?

## Traps

- **Counting a lone root twice.** Ask what the leaf walk finds when it starts at a root with no children. Let them run `lone-node`.
- **Forgetting to reverse the right side.** Ask which node of the right side comes straight after the last leaf. Let them run `right-chain-three`.
- **A side that stops too early.** Ask where the left side goes from a node with no left child. Let them run `example-3`: 4 is lost.
- **Adding a leaf to a side.** Ask which walk adds the leaf at the end of the left side. Let them run `root-two-leaves`.

## Prerequisites

- Walking a tree with recursion, left side before right.
- Telling a leaf from a node with children.
- Reversing a list.
