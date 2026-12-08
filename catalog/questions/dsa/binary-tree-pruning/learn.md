## Pattern

A tree question where each node's answer depends on its children's answers. Settle the bottom first, then decide the node.

## Key insight

A subtree is kept exactly when it holds a 1. That is true of a node when its own value is 1, or when one of its children's subtrees is kept. So if you handle the children first, the node's choice is a single check.

## Questions that lead there

1. For one node, how would you find out whether a 1 lies below it?
2. If you do that check for every node, how many nodes does each check revisit?
3. Which nodes do you need the answer for before you can decide on a node?
4. After both children are settled, what decides whether this node stays?
5. Can a node that holds 0 still be kept? When?
6. If the children are removed, what does the node look like, and does that change the answer for its parent?

## Traps

- **Removing only the first leaves.** Ask: "Once the bottom 0 is gone, what does the 0 above it look like?" Let them run `zero-chain-trap`.
- **Dropping a 0 node.** Ask: "Can a 0 sit above a 1?" Let them run `zero-root-with-one-below`.

## Prerequisites

- Recursion on trees, with the base case of an empty tree.
- The idea of visiting children before the node itself.
