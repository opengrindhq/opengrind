## Pattern

Turn the tree into a list in increasing order once, then answer every call by moving a position along the list.

## Key insight

The tree never changes, so one walk that takes the left subtree, then the node, then the right subtree can serve every call. The neighbours in its list are the next smaller and next larger values.

## Questions that lead there

1. Show `question`. The second call to next returns 2. Why does the prev after it return 1 and not 2?
2. At any node, which values come before it in increasing order, and which come after?
3. What is the simplest iterator you could build from that rule? Show `walk-again`, then step through it.
4. Compare the lists the moves build in that picture. What changes from one to the next?
5. How many nodes do 10,000 moves visit on a tree of 100,000 nodes? What could you keep to avoid that?
6. Show `write-once`, then step through it. When a value is written, where are all the smaller ones?
7. Which nodes are orange, and which of them is written first?
8. With the list stored, what do next and prev each have to do? Show `move-position`, then step through it.
9. Where is the position before the first call? What must each check compare at the two ends?

## Traps

- **Saying a value lies before the smallest one.** Ask what is on the left when the position is on the first place. Step through the first-value-trap picture, then let them run `edge-single-node`.
- **Looking only for a right child.** Ask whether a leaf, a node with no children, can have a larger value after it. Step through the right-child-trap picture, then let them run `edge-no-prev-after-first`.
- **Starting the position at 0.** Ask what the first next would return. Let them run `example-1`: it returns 2, and 1 was due.
- **Walking the tree with recursion.** Ask how deep the calls go on a chain of 100,000 nodes. The runner here allows calls that deep, so `large-deep-chain` still passes, but an ordinary call stack would overflow.

## Prerequisites

- What a binary search tree is, and its left and right subtrees.
- An in-order walk of a binary tree, done with a loop and a stack.
- Reading a list by place, starting at 0.
