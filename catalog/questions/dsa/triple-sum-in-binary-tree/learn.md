## Pattern

Collect the values, sort them, then fix one value and search the rest from both ends for the two others that complete the sum.

## Key insight

With the values in order, a pair taken from the two ends can be steered. A sum that is too small means the low end must move up, and a sum that is too large means the high end must move down. The value that is passed over cannot be part of a match: with the current high end it is already too small, and any smaller high value only makes it smaller.

## Questions that lead there

1. How many triples are there for 1000 nodes, and how long does checking each one take?
2. Does the shape of the tree matter for the sum, or only the values?
3. If you fix the first of the three values, what sum must the other two make?
4. In a sorted list, what does a pair sum that is too small tell you about the low end?
5. Which end can you safely move, and what does that rule out?
6. How does that turn the search for the other two into one pass?

## Traps

- **Using one node twice.** Ask whether one node can count as two of the three. Let them run `reuse-trap`.
- **Dropping repeated values.** Ask what happens to a second node that holds the same value. Let them run `dup-trap`.
- **Always including the root.** Ask whether the root must be one of the three. Let them run `root-trap`.

## Prerequisites

- Visiting every node of a binary tree, in any order.
- Sorting a list and searching it with two indices.
