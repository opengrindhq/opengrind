## Pattern

Carry a running count down the tree, and let each child extend or restart it.

## Key insight

The run that ends at a node depends only on the run that ends at its parent. If the child continues the sequence, it is one longer; if not, it starts again at one. One walk from the root finds every run.

## Questions that lead there

1. Where is a run allowed to start? Must it start at the root?
2. For one node, which information from above does it need to know its own run?
3. When a child breaks the sequence, what is its run now?
4. How many times does each node need to be visited?

## Traps

- **Starting only at the root.** The best run can begin lower down. Let them run `start-below-root`.
- **Keeping the old count after a break.** A broken sequence has to start again at one. Let them run `mismatch-keeps-run`.
- **Counting edges instead of nodes.** A single node is a run of length 1. Let them run `lone-node`.

## Prerequisites

- Recursion or an explicit stack for walking a binary tree.
- Passing a value down a recursive call and keeping a best value outside it.
