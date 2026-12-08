## Pattern

A walk over a tree that visits each node after its children, with the answer built in that order.

## Key insight

A node must wait for everything beneath it. If you visit nodes in the mirror order (node first, children from the right) and read the result backwards, you get the postorder without any recursion.

## Questions that lead there

1. In a tree with one root and two leaves, which value has to be written last? Why?
2. If you write each node the moment you reach it, which order does that give for a chain of six nodes?
3. Each node can have any number of children. How many children does your walk handle, and why?
4. Could you write the node first, then the children from the right, and fix the order afterwards?
5. What does an explicit stack do that the call stack would also do?

## Traps

- **Stopping at two children.** Ask: "How many children can a node here have?" Let them run `wide-root`.
- **Writing each node before its children, and never flipping.** Let them run `chain-of-six` and compare the result with the order they expect.
- **Reading the root on an empty tree.** Let them run `no-nodes`.

## Prerequisites

- Recursion, or a stack, for visiting a tree.
- Why order matters when a node depends on its children.
