## Pattern

A sliding window of fixed size, as long as the number of 1s, that goes all the way round a circle.

## Key insight

The finished block holds every 1 and nothing else, so its length is known before you start. A start costs one swap for each 1 its block is missing, so the fullest block is the cheapest. Moving the block one place changes only two entries, so each count follows from the one before.

## Questions that lead there

1. Show `question`. When all the 1s are side by side, how long is that block?
2. So what is the one thing left to choose, and how many choices are there on a circle?
3. Pick a start. If the block already holds some of the 1s, how many swaps does it still need? Why is that always enough?
4. How would you find the fullest block with no cleverness at all? Show `every-block`, then step through it.
5. What happens to the block from start 4 on? How does the code find the positions after the last one?
6. How much reading is that for 100,000 entries, more than half of them 1s?
7. Compare two rows of the grid, one above the other. Which entries are different?
8. How do you get the new count from the old one? Show `slide`, then step through it.
9. When does moving the block leave the count unchanged?
10. What if the code stopped when the block touched the last position? Show `never-wraps`, then step through it.

## Traps

- **Stopping at the last position.** Ask: "Could the best block start near the end and carry on at the front?" Let them run `wrap-trap`.
- **Returning the 1s held, not the swaps.** Ask: "When every 1 is already together, how many swaps are needed?" Let them run `all-ones`.
- **Building on the longest run of 1s.** The best block may have a gap in it that one swap fills. Ask whether the longest run is always inside the cheapest block, and what the block costs. Let them run `mixed-short`.

## Prerequisites

- Arrays and running totals.
- The remainder operator, to come back to the front after the last position.
