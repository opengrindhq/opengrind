## Pattern

Fix the meeting cell, give every item a price, and add up the cheapest `k` quickly with prefix sums over sorted positions.

## Key insight

A created one always costs 2 moves. So only the ones within 2 cells are worth sliding in before creating, and the rest of the row matters only when `max_changes` runs out.

## Questions that lead there

1. Show `question`. Suppose Alice stands on cell 2. What does the one on cell 6 cost her?
2. How many moves does a brand new one cost, from creating it to taking it?
3. What if both cells beside her hold ones? Where could she create then?
4. So for a fixed cell, which `k` ones should she take? Show `price-list`, then step through it.
5. What does this repeat for every cell, and how long is that for 100,000 cells?
6. Which ones in the row are never worth sliding in, if she may still create?
7. What changes when `max_changes` is too small? Show `near-first`, then step through it, and stop at the two end cells.
8. Now you know how many slide in. How could you add their distances without visiting each one?
9. Show `two-sides`, then step through it. What does each brace give you?
10. How would you find how many come from the left, without trying every split?

## Traps

- **Charging one move for a created one.** Ask them to count both moves aloud. Let them run `trap-create-cost`.
- **Creating without limit.** Ignoring `max_changes` makes far ones look avoidable. Let them run `sparse-far-apart`, where every one must slide in.
- **Sliding in every one before creating any.** A far one can cost more than 2. Let them run `example-4`.
- **Only letting Alice stand on a one.** A row can hold no ones at all. Let them run `all-zeros-changes`.

## Prerequisites

- Binary search in a sorted list.
- Prefix sums: the sum of a stretch as one subtraction.
