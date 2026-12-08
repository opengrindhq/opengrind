## Pattern

Read a tree in order, which gives a sorted sequence, and look for the places where the order breaks.

## Key insight

A search tree read in order always rises. If two values were swapped, the order breaks in one or two places. The first break gives the first wrong value, and the last break gives the second. So the two values can be found in one pass, and swapped back in place.

## Questions that lead there

1. What do you know about the values when you read a search tree from left to right, in order?
2. Read a small tree in order, with two values swapped. Where does the order break?
3. If the two swapped values are far apart in the order, how many breaks are there, and which values are involved?
4. If the two swapped values are next to each other in the order, how many breaks are there?
5. How could you walk the tree in order without a stack or a list? What would you have to undo on the way back?

## Traps

- **Neighbours at the first break.** The two values can be far apart. Ask what swapping only the two values at the first break does to a larger tree. Let them run `far-leaves`.
- **Only one break.** When the two values are next to each other, the first and last break are the same place. Ask which two nodes should trade values. Let them run `adjacent-swap`.
- **Parents and children only.** A tree can look right at every parent and child and still be out of order. Ask what the walk in order shows. Let them run `far-leaves`.
- **A deep chain.** Every node has one child, so a walk by recursion goes 1,000 levels deep. Ask what happens to the call stack. Let them run `long-chain`.

## Prerequisites

- In-order traversal of a binary tree, with a stack.
- The idea that a search tree read in order is sorted.
- Pointers that can be changed and then restored, for the constant-space walk.
