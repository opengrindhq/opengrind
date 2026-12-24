## Pattern

A depth-first walk down a tree that carries a running minimum and maximum. Each node is measured against what is above it, so the walk hands that down.

## Key insight

The values above a node fill a stretch from the smallest to the largest. The furthest one from the node is always an end of that stretch. So two numbers per node are enough, and a parent hands them to its children after counting itself.

## Questions that lead there

1. Show `question`. Name one pair that counts and one that doesn't. Why don't 1 and 14 count?
2. Is it enough to measure each node against its parent? Show `parent-only`, then step through it to the end.
3. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
4. How many times was 14 visited, and why? How many pairs is that for one chain of 5,000 nodes?
5. Now stand on 14 and look up. The values above it are 6, 3 and 8. Which one matters, and could 6 ever matter more than both others?
6. So what is the least you need to know about everything above a node?
7. If you know those two numbers for a node, how do you get them for its children?
8. Show `carry`, then step through it. Why does 14 still wait with 3 and 8, after 6 was visited?
9. What should the root carry, with nothing above it?

## Traps

- **Measuring only against the parent.** Ask whether the best pair must be neighbours. Let them run `grandparent-gap`.
- **Using the whole tree's range.** Ask whether the smallest and the largest value are always one above the other. Let them run `global-range-trap`.
- **Carrying only the largest.** Ask what happens when every value is larger than those above it. Let them run `short-chain`.
- **Carrying only the smallest.** Ask what happens when a child is smaller than everything above it. Let them run `two-nodes-edges`.

## Prerequisites

- Walking a binary tree with a stack or recursion.
- Passing a value from a parent to its children.
- Keeping a running minimum and maximum.
