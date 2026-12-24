## Pattern

A total of grid distances splits into a row part and a column part, and the median is best for each part.

## Key insight

The meeting row alone decides the steps up or down, and the meeting column alone decides the steps across. So each can be chosen without the other. On one line, a move toward more friends than it leaves behind lowers the total, so the best place is the middle friend's.

## Questions that lead there

1. Show `question`. If the friends meet in the top left cell, how many steps does each one walk?
2. How would you find the best cell with no cleverness at all? Show `every-cell`, then step through it.
3. How many walks is that for a 200 by 200 grid with a friend in every cell?
4. Stay on the last step of `every-cell`. What do you notice along a row of the steps up or down? And down a column of the steps across?
5. So does the best row depend on the column you pick?
6. Now take friends on one line. Move the meeting cell one step. Who gets nearer, and who gets further?
7. When does the total stop falling? Show `slide`, then step through it.
8. Where would the best cell go if the far friend lived a hundred cells further away?
9. To find the middle friend, the positions must be in order. Can you get them in order without sorting? Show `in-order`.
10. Put it together. Show `meet`, then step through it.
11. What changes when the number of friends is even?

## Traps

- **Averaging the positions.** Ask what one far friend does to the average. Let them run `skewed-row`: the average gives 6, and the answer is 5.
- **Listing the columns while reading row by row.** Ask whether that list is in order. Let them run `mid-scatter`: its middle item isn't the median, and the total comes out as 8 where the answer is 6.
- **Trying only the friends' homes.** Ask whether the best cell must be someone's home. Let them run `example-1`: the best home gives 5, and an empty cell gives 4.

## Prerequisites

- Reading a grid row by row and column by column.
- The distance between two cells when you walk only up, down, left and right.
- Finding the middle item of an ordered list.
