## Pattern

Cheapest-cost tables built left to right, where each stair looks back at a fixed window of earlier stairs.

## Key insight

The cheapest way to reach a stair is the cheapest way to reach one of the up to k stairs before it, plus that jump. Once each earlier stair has its cheapest cost, the later stair needs nothing else. Fill the costs in order from the first stair, and the answer is the cost at the last stair.

## Questions that lead there

1. From stair 0, which stairs can the frog reach in one jump? Which can it reach in two?
2. Suppose you already know the cheapest cost to reach every stair before stair 5. What else would you need to find the cheapest cost to stair 5?
3. Does stair 5 need to look at every earlier stair, or only some of them? How far back can the frog have jumped from?
4. If you fill in the costs from left to right, is every cost you need already known when you need it?
5. Once every stair has a cost, which one is the answer?
6. How would you write the choice for one stair, using only the costs of the stairs before it?

## Traps

- **Only full jumps.** The learner takes only the one-stair hop or the full jump and ignores the rest. Ask whether the frog must always jump the full length. Let them run `skip-full-jump-trap`.
- **Window one stair too far.** They start the look-back one stair beyond the jump limit. Ask which stair is the furthest back the frog can jump from to land here. Let them run `typical`.
- **Adding every step.** They add up the height changes between neighbouring stairs. Ask whether the frog has to step on every stair. Let them run `best-inside`.

## Prerequisites

- Arrays and index arithmetic, including a range that cannot go below zero.
- Seeing that a route's cost can be built from the costs of the stairs before it.
- Taking the absolute value of a difference.
