## Pattern

Turn each row into a bitmask, keep one row for each different mask, and look for an all-zero mask or two masks with no shared bit.

## Key insight

With at most five columns, a balanced set exists only if a row of zeros or two rows with no shared one exist. So no set of three or more rows has to be tried.

## Questions that lead there

1. Show `question`. Which columns would break the limit if you added the last row to the answer?
2. How would you find a balanced set with no cleverness at all? Show `every-subset`, then step through it.
3. How many sets is that for 30 rows? For 10,000?
4. What must a single row look like to be balanced alone? Show `zero-row`, then step through it.
5. What must be true of two rows for them to be balanced?
6. Say no single row and no pair works. Could three or four rows still work? Show the rows of `fewest-ones`.
7. In a balanced set, how many ones can five columns hold in all? So how many ones does the row with the fewest have?
8. Every other row shares a column with that row. How many ones do its columns hold? Show the rest of `fewest-ones`.
9. How many different rows can five columns make? Show `row-numbers`, then step through it.
10. How do you test two of those numbers in one step? Show `pair-check`, then step through it.

## Traps

- **Looking only for pairs.** A row of zeros is an answer alone, and it may be the only row. Let them run `lone-zero-row`.
- **Rounding half up.** One row allows zero ones, not one. Let them run `one-cell`.
- **Testing the first row against the rest, and no other pair.** The pair may leave the first row out. Let them run `pair-off-first-row`.
- **Looking for the exact opposite of a row.** Both rows may hold a zero in the same column. Let them run `two-by-five-sparse`.

## Prerequisites

- Reading a grid by rows and columns.
- Binary numbers, and what bitwise AND does to two of them.
- Looking a value up in a hash map or an array.
