## Pattern

Rearranging the links of a tree so that one walk order becomes a single chain.

## Key insight

In the finished chain, a node's left subtree sits between the node and its right subtree. So the last node of the left part is the one that must point at the old right subtree. Move the left part in front of the right part, one node at a time, and the order comes out right with no extra memory.

## Questions that lead there

1. In the chain, what comes right after a node that has a left subtree?
2. What comes right after the last node of that left subtree?
3. What breaks if you move the left subtree into the right slot and forget the old right subtree?
4. How can you find the last node of a part while only following right pointers?
5. What must you remember as you move down the chain?
6. How many times is each node looked at in the whole walk?

## Traps

- **Losing the right side.** Ask: "Where does the right subtree go once the left one takes its place?" Let them run `balanced-full`.
- **Leaving left children behind.** Ask: "What should a node's left child be in a chain?" Let them run `left-chain`.

## Prerequisites

- Pre-order, in-order and post-order walks, and the order each one visits nodes in.
- Changing links in a linked structure without losing any nodes.
