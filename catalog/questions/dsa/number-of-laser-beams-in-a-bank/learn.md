## Pattern

Scan a list once and carry forward only the one fact that the next step needs.

## Key insight

An empty row neither blocks a beam nor adds one. So the only thing a new busy row needs from above is the device count of the last busy row. Keep that count and skip the empty rows.

## Questions that lead there

1. Which pairs of rows can a beam join?
2. Does an empty row stop a beam? Does it add one?
3. Two busy rows with an empty row between them: is there a beam between their devices?
4. With busy rows A, B and C in order, which of them can B's devices reach from above?
5. What single number about the rows already passed does a new busy row need?
6. How would that number change as you move down the bank?

## Traps

- **Joining only neighbouring rows.** Ask: "Does an empty row stop a beam?" Let them run `zero-row-between`.
- **Joining every pair of busy rows.** Ask: "What if a busy row sits between the two?" Let them run `three-busy-rows`.

## Prerequisites

- Counting characters in a string.
- Keeping one running value during a single pass.
