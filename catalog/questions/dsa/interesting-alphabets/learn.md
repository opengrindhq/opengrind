## Pattern

Nested loops: the outer loop picks a row, and the inner loop writes that row's letters from a start worked out from the row number.

## Key insight

Every row ends at the `n`-th letter, and row `i` holds `i` letters. So row `i` starts at position `n - i`, counting A as position 0.

## Questions that lead there

1. Show `question`. What is the same in every row, and what changes from one row to the next?
2. Suppose you looked at all `n` letters for every row. How could you tell whether a letter belongs in row `i`?
3. Number the letters back from the last one. Which numbers does row 2 keep? Show `look-at-all`, then step through the first two rows.
4. Where in a row are the crossed-out letters? Could one ever come after a kept letter? Step to the end.
5. So what is the only thing you need to know before you write a row?
6. Call A position 0. Where is the last letter of a row? If the row holds `i` letters, where is its first? Let them answer, then show `start-at-first` and step through it.
7. What moves when `i` goes up by one?
8. What comes out for `n = 0`? Does the code need a special case?
9. How many letters are written in all? Can any method write fewer?

## Traps

- **Starting every row at A.** The lengths are right, but the rows end at the wrong letter. `rows-1` still passes, so let them run `rows-2` and read the first row.
- **Starting one letter off.** Let them run `rows-1`. Starting at `n - i + 1` returns an empty string where A should be.
- **Collecting the longest row first.** One row has no order to get wrong, so let them run `rows-2`.
- **Padding the short rows with spaces.** The picture lines the rows up, but the strings hold letters only. Let them run `rows-2`.

## Prerequisites

- A loop inside a loop.
- Turning a position into a letter, such as adding it to the character code of A.
