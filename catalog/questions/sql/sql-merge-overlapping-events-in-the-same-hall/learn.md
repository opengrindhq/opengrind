## Pattern

Merging ranges that overlap inside each group, where one range can overlap the next only through a long range that spans both.

## Key insight

Sort one hall's bookings by start time and walk down the list. A booking joins the current block when it starts before the latest end seen so far. Otherwise it opens a new block. Only the furthest end matters, not the end of the row just above.

## Questions that lead there

1. In the North hall of the example, which pairs of bookings share a moment in time?
2. Does the 14:00 booking in North touch the block that ends at 12:00, and does it join that block?
3. If the 10:30 booking in North ended at 10:45 instead, would the first two bookings still merge?
4. In a hall where one booking covers the whole day, what does a short booking inside it see when it starts?
5. When a booking starts, which earlier end decides whether it joins the block: the row just above, or the furthest end so far?
6. Two halls both have a booking from 09:00 to 10:00 on the same day. What keeps them apart?
7. For each block, which two numbers describe it, and which bookings supply them?

## Traps

- **Checking only the row above.** A short booking inside a long one looks free. Ask: What does the short booking compare with, and what is still running? Let them run `nested-event`.
- **Merging at a shared edge.** One booking ends at 10:00 and the next starts at 10:00. Ask: Do these two share any moment? Let them run `touching-pairs`.
- **Ignoring the hall.** Equal times in two halls look like one block. Ask: Which hall owns this block? Let them run `same-times-other-hall`.
- **Missing the chain.** Bookings link up only through a middle one. Ask: Does the first booking overlap the last one, and does it still belong? Let them run `chain-merge`.

## Prerequisites

- Sorting rows by a time column.
- Comparing two time ranges for overlap.
- Grouping rows and taking a minimum or a maximum.
- Numbering rows with a running total.
