## Pattern

Dynamic programming on a grid, with a prefix minimum: the lowest value from the top-left corner down to each cell.

## Key insight

A chain of moves scores its last value minus its first. So each cell needs only the lowest value that can reach it, and the remembered values above and to the left already hold that.

## Questions that lead there

1. Show `question`. Where can a move from the purple cell go, and what does each move score?
2. Show `chain` with its two moves. What do they score together?
3. Which value is added once and taken away once? Now show the middle cancelling. What does a chain of ten moves score?
4. So which single moves are worth checking?
5. Fix the cell where the move ends. Which start is best for it? Show `every-start`, then step through it.
6. How many cells does the last step read? What happens with 100,000 cells?
7. Say each cell remembers the lowest value up to it. Which remembered values help the bottom-right cell? Show `two-areas`, one area at a time.
8. Is any start outside both areas? Does it matter that some cells are in both?
9. What should a cell remember for the cells after it? Show `lowest-walk`, then step through it.
10. Why is the gain worked out before the cell's own value is added in?

## Traps

- **Reading only the neighbours' own values.** Ask whether the best start could be two cells away. Let them run `corner-jump`.
- **One lowest value for the whole walk.** Ask: "Can that lowest cell reach this one?" Let them run `reversed-pairs`.
- **Starting the best score at 0.** Ask what the answer is when every value falls. Let them run `falling-stairs`.
- **Letting a cell be its own start.** That scores 0 without moving. `falling-stairs` catches this one too.
- **Largest value minus smallest value.** Ask which of the two cells comes first. Let them run `example-1`.

## Prerequisites

- Walking a grid row by row.
- Keeping the lowest value seen so far in a list.
