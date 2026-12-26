## Pattern

Keep the changes and leave the data alone. Work out a value only when someone asks for it.

## Key insight

Four corner numbers and a value describe an update, however big its block is. So keep each update as one entry and leave the starting grid as it is. A cell holds the value of the newest entry whose block covers it. If no entry covers it, it holds its starting value.

## Questions that lead there

1. Show `question`. Which cells does the first update change? Which cell do both updates change, and what does it hold at the end?
2. What is the plainest way to do an update? Show `every-cell`, then step to the first update. What does each orange cell cost?
3. How many writes could one update need on a 100 by 100 grid? How many cells does a read look at?
4. What is the least you must remember about an update?
5. Show `pile`, then step to the first update. What was added, and what happened to the grid?
6. Step to the read of row 2, column 0 after the first update. Why is the starting value still right?
7. Step to the last read. Which entries must miss the cell before you may use the starting grid?
8. If two blocks cover the same cell, which entry should win? So at which end should a read start?
9. Show `look-back`, then step through the first read. Why is it safe to go past the newest entry?
10. Step to the second read. Both entries cover this cell. Why may we stop without looking at the older one?
11. Show `oldest-first`, then step to the first read. What went wrong, and why are the next two reads right?
12. What do an update and a read cost now? When would writing every cell be the better choice?

## Traps

- **Reading from the oldest entry.** A value that was painted over comes back. Ask: "Which of the two was painted last?" Let them run `nested-boxes`.
- **Checking only the newest entry.** An older entry can still cover the cell when the newest one misses it. Let them run `old-covers-new-misses`.
- **Leaving out the last row or column.** Both corners belong to the block. Ask: "Is the bottom-right corner painted?" Let them run `bottom-right-corner`.

## Prerequisites

- Reading a cell of a grid by its row and column.
- Writing a class with several methods that share its fields.
- What O(1) per call means.
