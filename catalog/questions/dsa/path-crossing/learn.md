## Pattern

Turn each step into a position on a grid, then look for a position that repeats.

## Key insight

Two steps cross when they land on the same square. Each square can be identified by its coordinates, so remembering every square visited so far lets you check each new one in one lookup.

## Questions that lead there

1. What does a single step change: the direction, or the position?
2. Where is the walker before the first step? Does that square count?
3. If the walker lands on a square, how would you know whether it was already there?
4. Could a check of only the last step ever catch a walk that returns to the origin after a longer loop?
5. What do you need to remember about each square you pass, and how would you look it up quickly?

## Traps

- **Forgetting the origin.** Ask whether the start is a place the walker can return to. Let them run `two-steps-back`.
- **Checking only the reverse of the last step.** Ask what a square loop looks like from the inside. Let them run `square-loop`.
- **Looking at which directions appear.** Ask whether a path that goes north, east, and then south has to come back to a square it already used. Let them run `north-then-south-away`.
- **Walks that are only straight.** A walk like `EEEEEEEE` never crosses. Check that the answer stays false. Let them run `straight-east`.

## Prerequisites

- Coordinates on a grid, and adding a step to a position.
- A set or a hash table for quick membership checks.
