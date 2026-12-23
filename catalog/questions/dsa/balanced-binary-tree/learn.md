## Pattern

A rule that must hold at every node, checked from the bottom up. Each node passes one number to its parent.

## Key insight

A node's height is one more than the height of its taller side. So if the children already know their heights, the parent can check its own balance and work out its own height without counting anything again. One visit to each node checks the whole tree.

## Questions that lead there

1. Show `question`. For one node, which two numbers decide whether it is balanced?
2. Is it enough to compare the two sides of the root? Show `root-only`, then step through it. Which nodes did it never check?
3. Suppose you measure both sides afresh at every node. How many times is a node near the bottom counted?
4. If you know the heights of a node's two sides, how do you get the node's own height?
5. So which must be visited first, a node or its children?
6. Show `heights`, then step through it. Where does node 2 get its two numbers from?
7. What height does an empty side have?
8. When one node fails, what can you say about the whole tree? Show `first-failure`, then step through it. Why can the walk stop at node 5?

## Traps

- **Checking only the root.** Ask what happens at a node lower down. Let them run `root-only-trap`.
- **Allowing a gap of two.** Ask for the largest gap the statement allows. Let them run `step-two-trap`.
- **Checking only the top few levels.** Ask how deep a failure can hide. Let them run `small-fault-spine`.
- **Forgetting the empty tree.** Ask what the answer is when there is no root. Let them run `empty-tree`.

## Prerequisites

- Binary trees: a node, its left and right children, a leaf, and the height of a subtree.
- Recursion, or a list used as a stack, to visit children before their parent.
