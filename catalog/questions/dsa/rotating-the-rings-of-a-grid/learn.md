## Pattern

Work ring by ring: list each ring's cells in order, then do all the turns as one cyclic shift.

## Key insight

A ring with L cells reads the same after L turns. So only the remainder of k divided by L matters, and each ring has its own L.

## Questions that lead there

1. Show `question`. Which cells can the value in the top-left corner ever reach?
2. How would you carry out one turn of one ring without losing a value?
3. Now do that k times. Show `turns`, then step through it. What happens to the tinted value's place in its line at each turn?
4. Stop at the fourth turn. What do you notice about the inner ring? What will the next turn do to it?
5. So for a ring of 4 cells, how many turns do a billion turns really amount to? What about the outer ring of 12?
6. To move a ring in one go, we need its cells in order. Who should list each corner? Show `list-ring`, then step through it.
7. The cells are listed clockwise and the values move counter-clockwise. After a few turns, does a cell hold a value from ahead of it in the list, or from behind?
8. What if that place is past the end of the list? Show `slide`, then step through it.

## Traps

- **Turning only the border.** Ask what happens to the four cells in the middle of a 4 by 4 grid. Let them run `inner-rings-move`.
- **Turning the wrong way.** The list runs clockwise, so a counter-clockwise turn takes values from ahead, not from behind. Let them run `two-by-two-once`.
- **Counting the corners twice.** 2 × (rows + columns) counts each corner twice, so it is four too many. Ask how many cells a 2 by 4 ring has, then let them run `full-cycle-jump`.
- **Writing into the grid being read.** Ask where the first cell's old value is once it has been overwritten. Let them run `two-by-two`.
- **Carrying out every turn.** Ask how long a billion turns would take. Let them run `max-limit-turns`.

## Prerequisites

- Reading and writing cells of a grid by row and column.
- The remainder of a division, and using it to wrap around the end of a list.
