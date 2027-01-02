## Pattern

Mark first, count second. One pass notes which rows and columns hold a 0, and a second pass checks each 1 against those notes.

## Key insight

A 1 flips exactly when its row or its column holds a 0. How many zeros reach it makes no difference. So each row and each column needs only a yes or no, and each 1 is asked once.

## Questions that lead there

1. Show `question`. Which cells does the one 0 flip, and how many is that?
2. Two zeros can reach the same 1. How many flips is that?
3. How would you count with no cleverness at all? Show `each-zero`, then step through it.
4. Why list every 0 before the first flip? What would the scan think of a cell it had just flipped?
5. The last 0 flipped nothing. Who had already walked its row, and who had walked its column?
6. So what does a second 0 in the same row add?
7. Turn it around: pick one 1. What do you need to know to say whether it flips?
8. How little can you store for each row and each column? Show `mark` and step through it.
9. Column 1 was set to true twice. Did that change anything?
10. Show `count` and step through it. The first cell has two yeses. Why does the total go up by only one?
11. Could you count in the same pass that fills the lists? What might a later row still change?

## Traps

- **Adding row sums and column sums.** Ask: "Which 1s are in both sums?" Let them run `double-count-trap`.
- **Flipping in the matrix being read.** Ask how the scan can tell a flipped cell from an original 0. Let them run `example-1`.
- **Checking only the rows.** Ask: "Can a 1 flip when its row is all 1s?" Let them run `one-zero-row`.
- **Needing both lines to hold a 0.** Ask whether one 0 is enough to flip a cell. Let them run `zero-corner`.
- **Counting the zeros as well.** Ask what a 0 on a marked line turns into. Let them run `all-zeros`.
- **Counting before every row is read.** Ask what a 0 in the last row does to the cells above it. Let them run `zero-bottom-right`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Keeping a list of true and false values, one for each row or column.
