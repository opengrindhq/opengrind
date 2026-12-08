## Pattern

Splitting a sorted range in half, using the middle as the root, and building each half the same way.

## Key insight

Sorted values already say which side of each node a value belongs on. The only choice is the root. Taking the middle makes the two sides as close in size as possible, which keeps the tree balanced at every level.

## Questions that lead there

1. For a sorted list, which values must be on the left of a node, and which on the right?
2. Which value should be the root so that neither side is much bigger than the other?
3. If you add values one after another in sorted order, what shape does the tree take?
4. After you choose the root, what two smaller problems remain?
5. When does the recursion stop?

## Traps

- **Adding values in order.** Ask what shape the tree has when each new value is larger than all the ones before. Let them run `rising-trap`.

## Prerequisites

- Binary search trees: left smaller, right larger.
- Recursion on a range of indexes.
