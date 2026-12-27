## Pattern

A hash map from a cell's whole name to its number, holding only the cells that were set.

## Key insight

A cell that was never set counts as 0, so a missing entry already gives the answer. The whole name, with every digit of the row, is what tells one cell from another.

## Questions that lead there

1. Show `question`. What does `B3` count as after the reset, and why does the last call return 4?
2. How would you store the sheet with no cleverness at all? How many slots is that for 1,000 rows?
3. If only one cell is ever set, what do all the other slots say?
4. So which cells do you really have to store? What should a read do when it finds nothing?
5. What should a reset do to the stored cell? Show `kept`, then step through it.
6. You are given the text `=A1+2`. How do you get the two terms out of it?
7. How can you tell a number from a cell name by looking at one character? Show `terms`, then step through it.
8. Which part of a name do you need to keep? What if we kept the letter and one digit? Show `cut-name`, then step through it.
9. What does each call cost, and what does the space depend on?

## Traps

- **Keeping only part of the name.** With the letter and one digit, `A1` and `A10` become one cell. Let them run `trap-two-digit-rows`.
- **Expecting every cell to have an entry.** A cell that was never set has none, and a plain read of it fails or gives nothing. Let them run `all-empty`.
- **Removing an entry that isn't there.** A cell may be reset before it was ever set. Let them run `reset-never-set`.
- **Adding to the old number.** Setting a cell replaces its number. Let them run `set-twice`.
- **Looking up a number as if it were a cell.** The 5 in `=5+7` has no entry, so it would count as 0. Let them run `example-2`.
- **Forgetting that rows start at 1.** This one is for a full grid: row 1,000 sits at position 999. Let them run `far-corner-cells`.

## Prerequisites

- Storing and finding a value by its key in a hash map, with a default when the key is missing.
- Splitting a text at a character, and turning digits into a number.
