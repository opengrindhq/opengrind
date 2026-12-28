## Pattern

Don't carry out an update on every cell. Write down what it means for each line, and work out a cell or a count only when asked.

## Key insight

Two flips of one line cancel, so each line needs one bit: flipped an odd number of times or not. A cell is 0 exactly when its row's bit equals its column's bit. So a line's zeros are the crossing lines whose bit matches its own, and two running counts give that number at once.

## Questions that lead there

1. Show `question`. What does the first query do, and what does the fourth one ask?
2. How would you answer with no cleverness at all? Show `flip-cells`, then step through it.
3. After the first column flip, why is its cell in row 2 back to 0?
4. How many cells can one query touch when the grid is 100,000 by 100,000?
5. What does a row look like after two flips? After three? So what must you remember about it?
6. Which flips can change one given cell? When is it 0? Show `two-bits`, then step through it.
7. A count now compares bits. Does it matter which columns match, or only how many?
8. What number could you keep up to date so that a count reads no column at all?
9. If a row's bit is 1, which columns give its zeros? And if its bit is 0? Show `two-counts`, then step through it.
10. What must happen to the count when a line is flipped back?

## Traps

- **Counting flips instead of keeping a bit.** Ask: "What does a row look like after it is flipped twice?" Let them run `double-flip-row`.
- **Adding to the running count on every flip.** Ask: "Can more rows be flipped than the grid has?" Let them run `repeated-flips-cancel`.
- **Ignoring the line's own bit.** Ask: "This row is flipped too. Which of its cells are 0 now?" Let them run `crossing-flips`.
- **Using the row count for a row query.** A row's cells sit in different columns, so it needs the column count. Let them run `fat-matrix`.
- **Mixing up the two lengths.** A row has one cell for each column. Let them run `no-flips`.

## Prerequisites

- Walking one row or one column of a grid.
- XOR with 1 turns a bit over: 0 becomes 1, and 1 becomes 0.
- Keeping a running count as things change, instead of counting again.
