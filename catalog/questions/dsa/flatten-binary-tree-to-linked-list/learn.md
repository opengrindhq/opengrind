## Pattern

Relinking a tree in place, by moving whole subtrees so that its pre-order never changes.

## Key insight

In pre-order, a node's right subtree is read after everything in its left subtree. So the right subtree can hang from the left subtree's rightmost node without changing the order. That frees the right slot for the left subtree. Repeat down the chain and no list is needed.

## Questions that lead there

1. Show `question`. In what order does the chain list these nodes?
2. What would you do if extra memory were free? Show `list-then-link`, then step through it.
3. Why does the list have to be finished before the first link changes?
4. Now without the list. Show `one-splice` up to the first tree. Which node is read just after the left subtree ends?
5. Where could the right subtree hang so that it is still read after the left one? Show the next stage, then the tree after the splice.
6. Read both trees in pre-order. What changed in the order?
7. Which node do you handle next? Show `splice-down`, then step through it.
8. In that run, 20 hangs from 7 while 6 is still on 7's left. Why is the order still right, and when does 6 get its place?
9. A search runs inside the loop. Can two searches pass the same node?

## Traps

- **Losing the right subtree.** Ask: "Where does the right subtree go once the left one takes its place?" Let them run `balanced-full`.
- **Leaving left links behind.** Ask: "What should a node's left child be in the finished chain?" Let them run `left-chain`.
- **Thinking you need the last node read.** That works too, but the rightmost node is easier to find and just as safe. Ask what is still on its left, and when that is read.
- **Clearing the left link too early.** Ask which link still leads to the left subtree at that moment.

## Prerequisites

- Pre-order: a node, then its left subtree, then its right subtree.
- Changing links in a linked list without losing the rest of it.
