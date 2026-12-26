## Pattern

An in-order walk of a tree that changes the links as it goes, keeping only the node that joined the list last.

## Key insight

Each pointer is finished with before the list needs it. When a node joins the list its left side is done, so its left pointer is free. Its right pointer changes only when the next node joins, and by then the walk has already gone right.

## Questions that lead there

1. Show `question`. Which node comes first in the list? Is it the root?
2. How would you do it with no care for space? What would you store, and what would you link afterwards?
3. Each node has only two pointers. What do they hold now, and what must they hold at the end?
4. When node 1 joins the list, which nodes are already in it? So does the walk still need its left pointer?
5. Which node must we remember to make the two links? Show `relink-walk`, then step through it up to node 1.
6. The right pointer of node 1 still leads to 3. When does it change, and where is the walk by then? Take the next step.
7. What waits on the stack, and why is the last one put on the first one needed?
8. Now without the stack. What did it give us that the tree could not?
9. Which node is the last one visited before 1? What is in its right pointer? Show `threaded-walk`, then step through it.
10. When the walk meets a node the second time, how does it know the left side is done?
11. What does that second search cost on a path that turns left, right, left, right?

## Traps

- **Returning the root.** Ask where the list starts when the root has a left side. Let them run `left-chain`.
- **Clearing the right pointer too early.** Ask what can still be reached after the cut. Let them run `right-pair`.
- **Linking one way only.** Ask where the left pointer of the root leads if nobody changes it. Let them run `zigzag`.
- **Stopping when the stack is empty.** Ask what is left once the root of a chain of right children has joined. Let them run `right-chain-long`.
- **Reading an empty tree's root.** Let them run `empty-tree`.

## Prerequisites

- Binary trees, and an in-order walk of one.
- Singly and doubly linked lists.
- A stack: the last item added is the first one taken off.
