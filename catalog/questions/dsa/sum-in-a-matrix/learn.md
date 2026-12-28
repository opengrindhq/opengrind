## Pattern

Sort each row on its own, then read across the rows one position at a time.

## Key insight

A row always gives up its numbers from largest to smallest, whatever the other rows do. So once each row is in that order, a number's position says which round takes it, and each column is one round.

## Questions that lead there

1. Show `question`. Which numbers leave in round 1, and which one scores?
2. Play round 2 by hand. What did you have to do again in every row?
3. Look only at row 1. In what order do its numbers leave? Could another row change that order?
4. So what could you do to each row once, before the first round? Show `line-up`, then step through it.
5. In the finished grid, what does one column hold?
6. How do you get the score from the columns? Show `rounds`, then step through it.
7. What should round 3 do about row 2, which is already empty? When does the game end?
8. What if we skip the sorting and read the columns as given? Guess the score first, then step through `given-order`.
9. Where does most of the time go: putting the rows in order, or reading the columns?

## Traps

- **Reading the rows as given.** Ask: "Is the first number of a row the one round 1 takes?" Let them run `unsorted-trap`, where it returns 21 and the answer is 15.
- **Sorting from smallest to largest and reading from the front.** It works when all rows have the same length, so it looks right. Let them run `example-1`, where it returns 15 and the answer is 14.
- **Stopping at the shortest row.** Ask who still has numbers after that row is empty. Let them run `ragged-small`, where it returns 6 and the answer is 11.
- **Adding every number taken.** Only the biggest number of a round scores. Let them run `one-column`, where it returns 13 and the answer is 7.
- **Sorting numbers as text in JavaScript.** A plain `sort()` puts 9 after 10, so it needs a comparison function. Let them run `large-full-random`, where the score comes out too high.

## Prerequisites

- Sorting a list from largest to smallest.
- Rows and columns of a 2D list, with rows of different lengths.
- Finding the largest of several numbers in one pass.
