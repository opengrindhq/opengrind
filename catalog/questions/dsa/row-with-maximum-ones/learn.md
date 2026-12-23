## Pattern

A running maximum. Walk down the rows once and keep only the best row seen so far.

## Key insight

A beaten row can never be the answer, because the row that beat it is still there with more ones. So one row and its count are all you need to remember. Replace them only when a row has strictly more ones, and the smallest row number wins every tie.

## Questions that lead there

1. Show `question`. Which row has the most ones here? How did you find it?
2. Two rows have the same count. Which one does the question want?
3. You could write down every row's count and search the list. Which of those counts would you never look at again?
4. Suppose a row is beaten. Can it still be the answer later? Why not?
5. So what do you need to remember as you go down the grid?
6. Show `scan` at its start, then step through it. Before each step, ask: will this row take over?
7. At row 3: it has more ones than row 2. Why doesn't it take over?
8. At the last row: its column reaches the line. Why doesn't it take over?
9. What should the best count be before any row is counted? Try your choice on a grid of zeros.

## Traps

- **Letting a tied row take over.** Ask: "Which row does the question want on a tie?" Let them run `ties-three-rows`.
- **Comparing only with the row above.** Ask: "Row 2 beats row 1. Does it also beat row 0?" Let them run `neighbour-trap`.
- **Starting with no row and a best count of zero.** Ask: "Which row wins when there are no ones at all?" Let them run `all-zeros`.

## Prerequisites

- Loops over a list of lists.
- Counting with a running total.
