## Pattern

Build a tree in one pass over its listing, handing each subtree the limits its values must stay between.

## Key insight

A subtree's root is always the next unused value. If that value is outside the subtree's limits, the subtree is empty and the value waits for a later slot.

## Questions that lead there

1. Show `question`. Which value must be the root, and why?
2. Insert the values in the order listed. When 5 arrives, is its parent already in the tree? Show `insert-each`, then step through it.
3. What does that cost when the tree is one long chain?
4. After the root, which values come first in the listing, the smaller ones or the larger ones? Why are they never mixed?
5. So what do you need to find to split the listing? Show `two-blocks`, then step through it.
6. Look at one subtree on its own. If it isn't empty, which value in the listing is its root?
7. After 5 is placed, the next value is 15. Can it go on the left of 5? On the right of 5, while still under 10?
8. What limits does a node hand to its left slot, and to its right slot? Show `limits`, then step through it.
9. When a slot turns a value down, does the position move? Why not?

## Traps

- **Stopping the search one place short.** Ask where the split is when every value after the root is smaller. Let them run `descending-pair`.
- **Giving the left slot the parent's high limit.** Ask what stops a value above the parent from going left. Let them run `mixed-tree`.
- **Sorting the values and building a balanced tree.** Ask what the listing's order says that the sorted order does not. Let them run `ascending-chain`.
- **A copy of the position in each call.** Ask what the right slot reads after the left slot has used three values. Let them run `balanced-seven`.

## Prerequisites

- Binary search tree order: smaller values left, larger values right.
- Preorder traversal: node, left subtree, right subtree.
- Recursion on a tree, passing extra information down.
