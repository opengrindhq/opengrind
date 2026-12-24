## Pattern

Probability dynamic programming, move by move over the board: keep one chance per square, and work out each new board from the one before.

## Key insight

Two paths that stand on the same square after the same number of jumps have the same future. So add their chances into one number, and forget the paths.

## Questions that lead there

1. Show `question`. From the corner, what is the chance of staying on for one jump?
2. After that jump the knight is on a new square. Does it still have the same number of safe jumps?
3. How could you get the answer with no cleverness? Show `every-path`, then step through it.
4. How many paths could there be for 100 jumps?
5. Look at the last column of the tree. Which squares are there twice? Would anything after that point differ between the two?
6. So what is the least you must remember about each square?
7. Show `spread` at its start. The knight has made no jump. What does each square hold?
8. Step through the first jump. How much does each target get, and where did the rest go?
9. Step on. Two shares reach the same square. What do you do with them?
10. The jumps are done. How do you read the answer off the board?

## Traps

- **Reusing the first jump's chance.** Ask: "Are the jumps from the next square the ones the knight had at the start?" Let them run `five-centre-two`.
- **A bounds check one short.** Ask: "What is the last valid row index?" Let them run `two-by-two-corner`.
- **Writing into the board being read.** Ask: "Could a chance move twice in one jump?" Let them run `example-1`.
- **Overwriting instead of adding.** Ask: "What if two paths land on one square?" Let them run `example-4`.

## Prerequisites

- Two-dimensional grids and nested loops.
- Splitting a probability into equal shares, and adding the chances of things that can't happen together.
