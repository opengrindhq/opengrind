## Pattern

Scan each line of a grid in pieces: cut it at the blocked cells, then check each piece as a whole.

## Key insight

The word must fill a whole stretch between two blocks or edges. A longer stretch leaves a cell touching the word, and a shorter one has no room. So the length picks the stretches, and only those need their letters read, once in each direction.

## Questions that lead there

1. Show `question`. In which ways can the word lie on this board?
2. What must be true of the cell just before the word, and the cell just after it?
3. With no cleverness, what would you try? How much work is that on one open row of 200,000 cells?
4. Look at the top row. Where could a three-letter word go? Show `leftover`, then step through it.
5. So how long must a stretch be to hold the word?
6. How would you find the stretches in one line, in one pass? Show `cut-line`, then step through it.
7. What closes a stretch when the line has no block at its end?
8. The length is right. When does a filled cell rule the word out? Show `both-ways`, then step through it.
9. After the first reading fails, is the stretch finished?
10. Now search the whole board. Show `every-stretch`, then step through it. Which stretches never get their letters read?

## Traps

- **Reading the word only forwards.** Ask which way the word lies in this row. Let them run `reverse-only`.
- **Accepting part of a longer stretch.** Ask what touches the last letter. Let them run `stretch-longer-than-word`.
- **Searching only the rows.** Ask what happens on a board that is one cell wide. Let them run `column-down`.
- **Closing a stretch only at a block.** Ask what ends the last stretch of a line with no block. Let them run `long-open-row`.

## Prerequisites

- Walking along the rows and the columns of a grid.
- Keeping a start and an end position while scanning a list.
