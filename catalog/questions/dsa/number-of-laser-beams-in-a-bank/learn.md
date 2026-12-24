## Pattern

Go down a list once and carry forward only the one number the next step needs.

## Key insight

An empty row neither blocks a beam nor adds one, and a busy row blocks everything above it. So a new busy row needs one number from above: how many devices the last busy row had. Multiply the two counts, then carry the new one.

## Questions that lead there

1. Show `question`. Row 1 is empty. Can a beam cross it? Can a beam cross row 2?
2. How would you count the beams with no cleverness at all? Show `each-device`, then step through it.
3. Compare the two devices in row 0. Why did they find the same partners?
4. Which row do a device's partners always sit in?
5. Two devices above and two below: how many beams, without drawing them? Show `row-below`, then step through it.
6. Now stand in the lower row and look up. Which one number do you need from the rows above?
7. What happens to that number at an empty row, and at a busy one? Show `carry-down`, then step through it.
8. What should the number be before the first busy row, so that row adds nothing?

## Traps

- **Joining only neighbouring rows.** Ask: "Does an empty row stop a beam?" Let them run `zero-row-between`.
- **Setting the carried count back to 0 on an empty row.** Ask what the row below the empty one still needs. Let them run `long-gap`.
- **Joining every pair of busy rows.** Ask: "What if a busy row sits between the two?" Let them run `three-busy-rows`.
- **Joining devices in the same row.** Ask which rows a beam's two ends may be in. Let them run `one-wide-row`.

## Prerequisites

- Counting characters in a string.
- Keeping a running value during a single pass.
