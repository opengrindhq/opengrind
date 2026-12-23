## Pattern

Keep a set for every group an item belongs to, and ask those sets before adding the item.

## Key insight

Every filled cell belongs to one row, one column and one box. Two equal digits break a rule only when they share one of those three. So a set of the digits seen so far in each one settles the question in a single walk.

## Questions that lead there

1. Show `question`. What are the three rules, and which cells does each one cover?
2. Two equal digits on the board: when is that fine, and when does it break a rule?
3. How would you check one filled cell with no cleverness at all? Show `rescan`, then step through it.
4. Why is a count of 1 fine? What does a count of 2 mean?
5. How many cells did each step read? What did it read that an earlier step had read already?
6. After reading part of a row, what is the only thing you need to remember about it?
7. Which sets must a cell ask before its digit can join them?
8. Show `seen`, then step through it. When the second 5 is read, why is there no clash?
9. How do you get the box number from the row and the column? Try row 1, column 7, then row 2, column 6.
10. Two equal digits break a rule. Which of the two finds the repeat, and why is it always found?

## Traps

- **Forgetting the boxes.** Ask: "Do the two 3s in this board share a row or a column?" Let them run `box-only-trap`.
- **Counting empty cells.** Ask whether two empty cells break any rule. Let them run `two-blanks-trap`.
- **Two boxes sharing one set.** Ask which boxes get the same number if you only add the two divisions. Let them run `box-index-collision`.
- **Adding before asking.** Ask what a digit finds if it joins its sets first. Let them run `one-digit`.

## Prerequisites

- Nested loops over a grid.
- Whole-number division, to find which block of three a row or column is in.
- A set, and what one lookup costs.
