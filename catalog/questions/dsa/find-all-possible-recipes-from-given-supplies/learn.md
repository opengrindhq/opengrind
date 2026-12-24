## Pattern

Topological sort by counting: do whatever waits for nothing, then see what that unlocks.

## Key insight

A dish can become ready only when one of its own items arrives. So count what each dish still waits for, and let each item lower the counts of only the dishes that need it. At zero, the dish is made and becomes an item itself.

## Questions that lead there

1. Show `question`. Which dish can you make with only the pantry?
2. Once that dish is made, which other dish does it help?
3. How would you find every dish with no cleverness at all? Show `sweeps`, then step through it. Before each step, ask what the sweep will make.
4. In the first sweep, why was the sandwich skipped although bread was made in that same sweep?
5. Look at the last column of that table. Which checks are done again and again?
6. When bread is made, which dishes could become ready? Which ones can't have changed?
7. What is the least you must remember about each dish to know when it is ready?
8. Show `arrive`, then step through it. Before each step, ask which counts drop and who joins the queue.
9. Why does a made dish join the queue?
10. At the end, why are the dough and the starter still waiting?

## Traps

- **Reading the list once.** Ask: "What if a dish is listed before the dish it needs?" Let them run `chain-listed-backwards`.
- **Looking only in the pantry.** Ask: "Can a dish you just made be used in another one?" Let them run `roll-then-wrap`.
- **Making a dish every time its count drops, not only at zero.** Ask: "The soup needs water and onion. Is water enough?" Let them run `lone-dish-blocked`.
- **Counting an item as available because it is a dish on the list.** Ask: "Two dishes need each other. Which one is made first?" Let them run `mutual-need`.

## Prerequisites

- Maps from a name to a number, or to a list of names.
- A queue: add at the back, take from the front.
- Arrows between things, stored as a list for each thing.
