## Pattern

A check that must hold at every node, answered by passing one value up from the children to the parent.

## Key insight

Each node needs only the heights of its two subtrees. Computing those heights bottom-up, once per node, answers the question at every node in one visit. If any node is off by more than one, the whole tree fails.

## Questions that lead there

1. For one node, what two numbers decide whether it is balanced?
2. Where do you get those two numbers from?
3. If you compute a child's height, can the parent reuse it?
4. Does a node far down the tree matter to the answer? Why?
5. When one node fails, what can you say about the whole tree?

## Traps

- **Checking only the root.** Ask what happens to a node lower down. Let them run `root-only-trap`.
- **Allowing a difference of two.** Ask what the largest allowed difference is. Let them run `step-two-trap`.
- **Ignoring a failure deep in one branch.** Ask what a check of only the top three levels would miss. Let them run `small-fault-spine`.

## Prerequisites

- Binary trees: nodes, children, and the height of a subtree.
- Recursion or a stack, to visit children before a parent.
