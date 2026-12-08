## Pattern

Fix the walls of a stretch first, then choose the piece that is handled last. The two sides become smaller problems of the same kind.

## Key insight

Bursting changes the neighbours of other balloons, so the first balloon is a poor thing to fix. Fixing the last balloon in a stretch keeps two walls in place. Then each side is an independent stretch with those walls, and each one can be solved from shorter stretches.

## Questions that lead there

1. When one balloon bursts, what changes for the rest of the row?
2. Is there a balloon whose neighbours are always the same two?
3. If you choose that balloon last in a stretch, what can you say about the stretches on either side of it?
4. How long is the shortest stretch, and what is its best total?
5. How do the stretches of length 3 use the stretches of length 2?

## Traps

- **Bursting the biggest payout now.** Ask whether a small burst could make a big one possible later. Let them run `trap-greedy-now`.
- **Using the original neighbours.** Ask which balloons are next to a balloon at the moment it bursts. Let them run `trap-original-neighbours`.
- **The padded ends.** Ask what a missing neighbour is worth. Let them run `single-balloon`.

## Prerequisites

- Filling a table from short cases to long ones.
- Two-dimensional arrays indexed by a start and an end.
