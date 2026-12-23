## Pattern

Merging time ranges that overlap inside each group, where a chain of overlaps makes one block.

## Key insight

Sort each hall's bookings by start. A booking joins the current block when it starts before the latest end of all the bookings above it. Otherwise everything above is over, so it opens a new block. Mark each opening with a one, and a running total of the marks numbers the blocks.

## Questions that lead there

1. Look at North's lines. The 09:30 and 11:00 bookings never meet. Why are they in one block? (picture: bookings)
2. Join each booking to the ones it overlaps. Which range does the 09:30 booking get, and what does it miss? (picture: pairs)
3. Sort each hall by start. When the 11:00 booking starts, is everything above it over? Which end tells you? (picture: latest-end)
4. What should that column hold for the first booking of a hall? (picture: latest-end)
5. The 13:00 booking starts exactly at the latest end above it. Does it join the block or open a new one? (picture: blocks)
6. You have a one for each booking that opens a block and a zero for the rest. How can they give every booking its block number? (picture: blocks)
7. North and South both have a block one. What must the grouping hold, and which end does South's block take? (picture: merge)
8. What goes wrong at 11:00 if you compare it only with the end just above? (picture: wrong-tests)
9. With both halls in one list, what happens to North's 13:00 booking? (picture: no-hall)

## Traps

- **Checking only the row above.** The candidate compares each start with the end of one row. Ask: "What else is still running when the noon booking starts?" Let them run `nested-event`.
- **Merging at a shared edge.** The candidate joins a booking that starts just as the block ends. Ask: "Do these two bookings share any time?" Let them run `touching-pairs`.
- **Ignoring the hall.** The candidate walks one list for all halls. Ask: "Which hall does this block belong to?" Let them run `same-times-other-hall`.
- **Missing the chain.** The candidate merges each booking only with the ones it overlaps directly. Ask: "Does the first booking overlap the last one, and are they in one block?" Let them run `chain-merge`.

## Prerequisites

- Sorting rows by more than one column.
- When two time ranges overlap.
- Grouping rows, and taking a minimum or a maximum.
- What a window function is, at least in outline.
