## Pattern

Direct construction: split the sizes into cases, and give each case a fixed rule that makes every line equal.

## Key insight

Nothing needs to be searched. Lines agree when each one takes the same share of large and small parts. The staircase does that for odd sizes, flipping half the cells does it for sizes divisible by 4, and trading cells between four odd squares does it for the rest.

## Questions that lead there

1. Show `question`. What must each line add to for `n = 3`, and how could you know it before placing anything?
2. How would you find a square with no cleverness? Show `search`, then step through it. Why can't any 2 by 2 square work?
3. Would that search finish for `n = 5`? How many ways can 25 numbers fill 25 cells?
4. Show `staircase`, then step through it. Where does the walk go when it leaves an edge? When does it drop down?
5. Show `why-lines-agree` up to the groups. How many numbers of each group are in one row?
6. Show the places, then the facing pairs. Why do the diagonals come out right too?
7. Now take `n = 4` with the numbers in order. Which two numbers of the top row add to the same as the other two?
8. What happens to the row if you replace one of those pairs with 17 minus each number? Show `flip`, then step through it.
9. For `n = 6`, half the size is odd. What could you build from the staircase square? Show `four-blocks`.
10. Each top row is 27 short. Which single swap fixes a row and leaves every column alone? Show `swap`, then step through it.
11. Why does the middle row swap a different column?

## Traps

- **One even rule for every even size.** Ask for the sum of the first row at `n = 6`. Let them run `six-by-six`.
- **Swapping the same columns in the middle row.** The rows and columns all pass. Ask for the diagonals. Let them run `six-by-six`.
- **Starting the staircase in a corner.** The rows and columns still agree, but the diagonals don't. Let them run `example-1`.
- **Forgetting that `n = 2` has no answer.** Let them run `example-3`.

## Prerequisites

- Reading and writing a grid by row and column.
- Remainders, for wrapping from one edge to the opposite one.
