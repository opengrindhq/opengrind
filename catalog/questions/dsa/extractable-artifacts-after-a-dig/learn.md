## Pattern

Hash set membership: when the same "is it in the list?" question is asked again and again, put the list in a hash set first.

## Key insight

An artifact has at most 4 cells, so checking one artifact is short work. Only the question "is this cell dug?" is slow, and a hash set answers it with one lookup.

## Questions that lead there

1. Show `question`. Which artifacts can come out, and what keeps the other one buried?
2. An artifact is given by two corners. How do you list all of its cells?
3. How would you find out whether one cell is dug, with no cleverness at all?
4. Show `scan-digs`, then step through it. Why does the last search read the whole list?
5. How many comparisons could that be for 100,000 artifacts and 100,000 digs?
6. Does the order of the digs matter to the answer? What do you really need to know about a cell?
7. What could you build from the digs, once, so that each check is one lookup? Show `one-lookup`, then step through it.
8. After one cell of an artifact turns out to be missing, do its other cells matter?
9. Could you check only the two corners you were given? Let them answer, then show `corners-only`.

## Traps

- **Checking only the two corners.** Ask: "Which cells of a square artifact are not one of the two given corners?" Let them run `corners-trap`.
- **Leaving out the last row or column.** Ask: "How many cells does an artifact have when both of its corners are the same cell?" Let them run `wrong-cell-dug`.
- **Counting dug cells, not artifacts.** Ask: "One artifact has four dug cells. How much does it add to the answer?" Let them run `full-four-cell-row`.
- **A key that two cells share.** Ask: "If the key is row plus column, which cells look the same?" Let them run `domino-half-dug`.

## Prerequisites

- Two nested loops over the rows and columns of a rectangle.
- Adding to a hash set and asking whether something is in it.
