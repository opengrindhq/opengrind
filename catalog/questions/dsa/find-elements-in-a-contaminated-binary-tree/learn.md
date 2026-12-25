## Pattern

Tree traversal that hands each child a value worked out from its parent, once, into a hash set that answers every later question.

## Key insight

A node's value depends only on its parent's value and which side it is on. So one walk from the root recovers every value. The shape never changes, so that walk is never needed again: keep the values in a set, and each `find` is one look.

## Questions that lead there

1. Show `question`. Every node says -1. Which node's value do you know for certain?
2. What are the values of its two children? And of the left child's left child?
3. So what does a walk need to carry from a node to its child?
4. With no cleverness at all, how would you answer one `find`? Show `walk-again`, then step through the first find.
5. Step through the second find. What did it work out that the first one hadn't?
6. A target isn't in the tree. How many nodes does that find visit? What about 10,000 such finds?
7. Does anything about the values change between two finds? So when should they be worked out?
8. What could you keep the values in, so that "is it there?" takes one step?
9. Show `recover-once`, then step through it. What should happen where a child is missing?
10. Show `look-up`. What does each `find` do now, and what did the constructor pay?

## Traps

- **Giving both children the same rule.** Ask what the right child of the root holds. Let them run `right-child-trap`.
- **Stopping at a missing left child.** Ask whether such a node can still have a right child. Let them run `right-only-chain`.
- **Starting the root at 1.** Ask what the rules say the root holds, and what that does to the values below. Let them run `full-three-levels`.
- **Walking the tree inside find.** It is correct, but ask how many nodes a find visits when the target is missing, and how many finds there are.

## Prerequisites

- Walking a binary tree, with recursion or a stack.
- A hash set, and checking whether a value is in it.
