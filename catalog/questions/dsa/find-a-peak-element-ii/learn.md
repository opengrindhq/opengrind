## Pattern

Binary search over the columns of a grid that isn't sorted. Each look keeps a side that is sure to hold an answer.

## Key insight

Find the middle column's largest cell. If a cell beside it is larger, that cell beats the whole column. So the largest cell on that side beats the column too, and it is a peak.

## Questions that lead there

1. Show `question`. What makes the two green cells peaks? How many neighbours does the corner one have to beat?
2. Which one cell of any grid is sure to be a peak, and why? Show `scan`, then step through it.
3. How many cells does that read in a 500 by 500 grid?
4. Show `wall` up to the middle column. You have read one column. Which of its cells is sure to beat the ones above and below it?
5. Show the orange cell. The 16 beats 14. What does that say about 16 and the rest of the column?
6. Drop the column and everything to its right. Can the dropped column beat the largest cell on the left?
7. So what do you know about that cell? Show the last part of `wall`.
8. What do you do with the columns that are left? Show `halve`, then step through it.
9. After the second step there is a crossed-out column on both sides. Why can't either one beat the largest cell left?
10. The first step crosses out 20, a peak. Why is that fine?

## Traps

- **Taking any bump in the column.** Ask: "Is there a larger cell further down that column?" Let them run `trap-local-column-peak`, then step through its picture, local-trap.
- **Going towards the smaller neighbour.** Ask which side has a cell that beats the column. Let them run `trap-wrong-direction`.
- **Reading outside the grid.** The first and last columns have a side with no neighbour, which counts as -1. Let them run `single-column` and `corner-peak-top-left`.
- **Mixing up row and column.** The search moves over columns, but the answer is row first. Let them run `single-row`.

## Prerequisites

- Binary search on a list, with a low and a high end.
- Finding a peak in a list by going towards the larger neighbour.
- Reading a grid by row and column.
