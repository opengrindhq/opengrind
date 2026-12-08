## Pattern

Work level by level, then turn each level into a question about a permutation's trails.

## Key insight

Only nodes on one level can trade values, so each level is an independent job. For one level, compare where each value sits with where it belongs once sorted. Following those moves traces trails that loop back on themselves. A trail of c positions needs c minus 1 swaps, and the trails never help each other.

## Questions that lead there

1. Which nodes can ever trade values with each other? What does that split the problem into?
2. Take one level of three values. What is the fewest number of swaps that sorts it? Try it by hand.
3. For each position, where does its current value need to go? Draw an arrow from each position to that spot.
4. What does a single swap do to those arrows? Can it ever fix two positions at once?
5. How many swaps does a loop of c arrows need? So what do all the loops add up to?

## Traps

- **Counting out-of-order pairs.** Ask: "Take a reversed level of four. How many pairs are out of order, and how many swaps do you really need?" Let them run `inversions-trap`.
- **Counting misplaced values and halving.** Ask what happens to a three-value trail. Let them run `three-cycle-trap`.
- **Forgetting the visited marks.** Ask what happens to a loop of two when the walk starts from each of its positions in turn. Let them run `two-small-cycles`.

## Prerequisites

- Level-order traversal of a binary tree.
- Sorting a list and tracking which element went where.
- Following a chain of indices until it returns to its start.
