## Pattern

A grid walk where the answer for each cell is built from the answers for the cells after it. Work from the goal back to the start.

## Key insight

The health a hero needs when entering a room depends only on the rooms still ahead. So if you start at the end, each room needs just the cheaper of its two next rooms, plus its own cost, with a floor of 1. A single pass fills the whole table.

## Questions that lead there

1. Walk one route and track the lowest point. What single number decides the starting health for that route?
2. How many routes are there on a big grid?
3. Suppose you know what each room needs on arrival at the end. What does a room need, given the two rooms next to it?
4. Why is it safe to take the cheaper of the two next rooms?
5. Where do you start filling the table, and why does that order work?

## Traps

- **Stepping to the bigger neighbour.** Ask whether a room that looks better now stays better over the whole route. Let them run `greedy-trap`.
- **Forgetting the floor of 1.** Ask what the least health the hero can start with is, even in a room full of potions. Let them run `potion-only-room`.
- **Forgetting that a room's own value counts.** Ask whether the room the hero starts in changes his health. Let them run `single-monster`.
- **Judging a route by its final total.** Ask whether a potion at the end can save a hero who died on the way. Let them run `dip-then-potion`.

## Prerequisites

- Filling a table in a fixed order, so each cell uses cells already filled.
- Running totals, and the lowest point of a running total.
- Grid walks that move only right or down.
