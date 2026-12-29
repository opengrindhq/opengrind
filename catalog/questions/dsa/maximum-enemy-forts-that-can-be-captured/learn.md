## Pattern

One pass over a list, remembering only the latest position that isn't a filler value.

## Key insight

A stretch of enemy forts is judged by its two ends. If one end is your fort and the other is an empty spot, a move captures the whole stretch. No move goes past an end, so only the latest one has to be remembered.

## Questions that lead there

1. Show `question`. Which moves are possible in this row, and how many enemy forts does each one capture?
2. Take one of your forts. How far can its army go to the left? What can stop it?
3. How many different moves can one fort have, at most? Why?
4. Show `walks`, then step through it. Which walks capture nothing, and what ended each of them?
5. Which stretch was walked twice? How many times can one enemy fort be passed in total?
6. If you see only the two ends of a stretch, can you tell whether it can be captured? Does it matter which end comes first?
7. Reading from left to right, what do you need to remember when you reach the end of a stretch?
8. Show `scan`, then step through it. At position 4, nothing was captured. Why does `last` move there anyway?
9. How many enemy forts lie between positions `last` and `i`?
10. What happens to the enemy fort at position 0? And what would happen to enemy forts at the end of the row, with nothing after them?

## Traps

- **Counting a stretch between two of your own forts.** Ask what the army needs at the far end. Let them run `own-pair-trap`.
- **Moving only to the right.** Ask what happens when the empty spot comes before the fort. Let them run `blocked-then-left`.
- **Remembering a new position only after a capture.** Ask whether the army can pass one of your own forts. Let them run `run-of-ours`.
- **Counting enemy forts that the row ends on.** Ask where the army would stop. Let them run `open-ended-run`.
- **Counting one too many.** The difference of two positions includes one of the ends. Let them run `adjacent-only`, where nothing lies between.

## Prerequisites

- Arrays and a single pass over them.
- Counting the items strictly between two positions.
