## Pattern

Store the changes, not the result. Answer each read by looking back through the changes.

## Key insight

Each update touches a whole block at once, so writing it cell by cell is wasteful. At these limits it still fits (at most 500 updates of 10,000 cells), but it does not scale. Keep each update as one record instead. A cell's value is the value of the newest record that covers it, or the starting value when none does.

## Questions that lead there

1. What does one update cost if you write every cell it covers? How many updates can there be?
2. Could you leave the grid alone when an update arrives and work out the answer when someone asks?
3. For one cell, which updates matter? Does the order they arrived in matter?
4. When two updates cover the same cell, which one should win?
5. What does one query cost if you check every update?

## Traps

- **Scanning oldest first.** Ask: "If the centre is painted twice, which paint is on top?" Let them run `nested-boxes`.
- **Checking only the newest update.** Ask what happens when the newest update misses the cell. Let them run `old-covers-new-misses`.
- **Leaving out the bottom row or the right column.** Ask whether the corner belongs to the block. Let them run `bottom-right-corner`.

## Prerequisites

- Arrays and two-dimensional indexing.
- Reading a class with a constructor and methods.
