## Pattern

Repeatedly take the largest item out of a collection, change it, and put it back. Only the largest item matters at each step.

## Key insight

Each second needs just one fact: which pile is biggest. A structure that keeps the biggest value on top answers that without a full scan, and it stays correct after a pile shrinks.

## Questions that lead there

1. Each second, how much of the piles do you really need to look at?
2. How many times might the same pile be the biggest? Can a shrunk pile come back?
3. What does a full scan cost each second, and how many seconds are there?
4. What structure gives you the biggest item fast and lets you change it?
5. Once a pile reaches 1, what happens on the next seconds?

## Traps

- **Shrinking each pile once.** Ask: "After a pile shrinks, could it be the biggest again?" Let them run `recycle-trap`.
- **Timing the tail.** Ask what the piles look like once every pile is 1. Let them run `tail-after-long-k`.

## Prerequisites

- Priority queues or heaps, and what the top of a max-heap holds.
- Integer square roots, and why a floor is needed.
