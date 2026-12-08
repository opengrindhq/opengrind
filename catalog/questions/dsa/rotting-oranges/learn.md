## Pattern

Spread outward from many starting points at once, one ring per minute.

## Key insight

Every rotten orange starts the clock at minute 0. A fresh orange rots one minute after the first neighbour that reaches it. Searching outward ring by ring gives every orange its minute, and the last minute is the answer.

## Questions that lead there

1. If only one orange is rotten, how would you find when the far corner rots?
2. Each minute the rot moves one step. Which fresh oranges does the first minute reach, and which does the second?
3. What if there are several rotten oranges? Can the search start from all of them together?
4. How do you keep track of each orange's minute when the search reaches cells in different orders?
5. When the search is over, how do you tell whether a fresh orange was missed?

## Traps

- **Starting from one rotten orange.** Let them run `both-ends-rot`.
- **Letting rot pass diagonally.** Rot only spreads along an edge. Let them run `diagonal-only`.
- **Nothing fresh at the start.** Ask what the answer should be when no orange is fresh. Let them run `already-clean`.

## Prerequisites

- Reading a grid as cells with four neighbours.
- A queue, and why processing it in order gives the first time each cell is reached.
