## Pattern

Dynamic programming over positions: the least cost of each stair, worked out from a fixed number of stairs before it.

## Key insight

Every route to a stair ends with one jump from one of the up to k stairs before it. If those stairs already have their least costs, add the jump to each and keep the smallest.

## Questions that lead there

1. Show `question`. What does one jump cost? From stair 0, which stairs can the frog land on first?
2. Is the cheapest next jump always the right one? What could go wrong later?
3. Show `last-jump` up to the stair to reach. Where could the last jump onto this stair have started? Now show the rest.
4. Suppose you knew the least cost to reach each of those stairs. What would you do with them? Does it matter which route the frog took to get there?
5. Show `fill` and step through it. At each step, what is the starting stair's cost, and what does the jump add?
6. When can a cost be written under a stair? Why is every cost we read already final?
7. Which cost is the answer?
8. What if we tried only jumps of 1 stair and of exactly k? Show `full-jumps`, then step through it. Which stair is ignored, and what does that lose?

## Traps

- **Always taking the cheapest next jump.** It can lead to an expensive one later. Let them run `best-inside`.
- **Only one-stair jumps and full jumps.** Ask whether the frog must use the full length. Let them run `skip-full-jump-trap`.
- **Looking one stair too far back.** Ask which stair is the furthest back the frog can jump from to land here. Let them run `typical`.
- **Adding up every step.** Adding the height changes between neighbouring stairs assumes the frog lands on all of them. Let them run `zero-hops`.

## Prerequisites

- Arrays, and a range of indices that must not go below zero.
- Two nested loops, and keeping the smallest value seen.
- The absolute difference of two numbers.
