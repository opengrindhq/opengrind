## Pattern

Dynamic programming on a grid, then the best answer on each side of every cut.

## Key insight

Two squares that share no cell always have a straight cut between them, along rows or along columns. For each cut, the best pair is the smaller of the largest square on one side and the largest on the other.

## Questions that lead there

1. Show `question`. A square of side 3 fits in this grid. Why isn't the answer 3?
2. How would you find the best pair with no cleverness at all? Show `every-pair`, then step through it.
3. What two numbers decide whether two squares share a cell? How many pairs could a 300 by 300 grid hold?
4. Two squares share a row and also share a column. What must they have in common? Show `apart`, one board at a time.
5. So what can you always draw between two squares that share no cell? How many places can it go?
6. Fix one cut. The largest square on one side has side 1 and on the other side 3. What pair can you make?
7. Now we need the largest square inside each part. If you know the squares ending just above, just left and on the diagonal, what ends at this cell? Show `ends`, then step through it.
8. Which cells get 1 without looking at any neighbour?
9. After the cut, why can't you read the same table? What would you store instead? Show `starts`, then step through it.
10. Show `cuts`, then step through it. Which cut wins, and could a cut between rows have found it?
11. How do you avoid searching each part again for every cut?

## Traps

- **Only cutting between rows.** Ask: "Can two squares sit side by side in the same rows?" Let them run `two-rows-trap`.
- **Reading the ending table on both sides.** Ask: "Where does that square begin? Is it still after the cut?" Let them run `big-full`.
- **Taking the larger side of a cut.** Ask what the second square would look like. Let them run `l-block`.
- **Placing the largest square first.** Ask what room it leaves for the other one. Let them run `example-4`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Keeping the largest value seen so far along a list.
- The largest square of usable cells in a grid helps, but the lesson builds it again.
