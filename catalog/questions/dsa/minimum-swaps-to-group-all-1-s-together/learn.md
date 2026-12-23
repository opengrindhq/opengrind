## Pattern

A sliding window of fixed size, as long as the number of 1s in the whole list.

## Key insight

The finished block holds every 1 and nothing else, so its length is known before you start. A place for the block costs one swap for each 0 inside it. Moving it one place changes only two entries, so each cost follows from the one before.

## Questions that lead there

1. Show `question`. When all the 1s are side by side, how long is that block?
2. So what is the one thing left to choose?
3. Pick a place for the block. Which entries inside it have to leave?
4. What does each of them trade places with, and are there always enough of those outside?
5. So what does a place cost? How would you find the cheapest with no cleverness at all? Show `every-block`, then step through it.
6. How much counting is that for 100,000 entries, half of them 1s?
7. Compare two rows of the grid, one above the other. Which entries are different?
8. The block moves one place right. How do you get the new count from the old one? Show `slide`, then step through it.
9. When does moving the block leave the cost unchanged?
10. Where must the block end on the last step? Show `stops-short`, then step through it.
11. What does the code do when there are no 1s?

## Traps

- **Stopping one step early.** Ask what happens when the best block sits at the far end of the row. Let them run `block-at-end`.
- **Only the front.** Ask whether the block has to start at the front of the row. Let them run `start-only`.
- **Worrying about an empty block.** With no 1s the window has length 0 and every cost is 0. Let them run `all-zeros`.

## Prerequisites

- Arrays and running totals.
- Updating a count when one item enters and one leaves.
