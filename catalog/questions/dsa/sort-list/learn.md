## Pattern

Split a list in the middle, sort each half the same way, and combine the two sorted halves. The sorting happens in the combining step.

## Key insight

Two sorted lists can be merged in one pass by always taking the smaller front node. If you can find the middle of a list in one pass, you can keep halving until each piece has one node, then merge back up. That gives n log n work.

## Questions that lead there

1. How long does it take to sort a list by inserting each node into a sorted part?
2. What would you give for two sorted lists joined into one?
3. How would you find the middle of a list you can only walk through once?
4. When two front nodes have the same value, which one goes first, and what happens to the other?
5. How many times can you halve a list of fifty thousand nodes?
6. Where does the leftover part go when one list runs out?

## Traps

- **A single bubble pass.** Ask: "Where does the smallest value end up after one pass?" Let them run `reversed-run`.
- **Merging equal values.** Ask: "Do equal values both belong in the answer?" Let them run `duplicates-mixed`.

## Prerequisites

- Linked lists: following next pointers and relinking nodes.
- Recursion, and the idea of a dummy head node.
