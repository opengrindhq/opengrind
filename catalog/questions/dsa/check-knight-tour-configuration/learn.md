## Pattern

Turn the grid around: from "which step is on this square" to "which square is this step on". Then check neighbours in step order.

## Key insight

One pass can write down the square of every step. After that, each move is two entries side by side, and a knight move has gaps of 1 and 2.

## Questions that lead there

1. Show `question`. What does the number on a square tell you?
2. Two squares are given by row and column. How can you tell that a knight can jump from one to the other?
3. Where must step 0 be? How would you find step 1 with no cleverness at all?
4. Show `search`, then step through it. What is the same about every search?
5. What would you write down so that you never have to search again?
6. Show `fill`, then step through it. Why don't the columns fill from left to right?
7. The table is full. Which two columns make one move?
8. Show `check`, then step through it. Why does the last move fail?
9. Every move in a grid is a knight move. Is the answer always true? Show `wrong-start`, then step through it.
10. Why don't we check that every square was visited?

## Traps

- **Forgetting where the tour starts.** Ask: "All the moves are fine. What else does the statement ask for?" Let them run `tour-from-the-middle`.
- **Checking that the gaps add up to 3.** Ask which pairs of gaps add up to 3. Let them run `straight-three-jump`.
- **Stopping one pair too early.** With `n * n` steps there are `n * n - 1` moves. Let them run `example-3`, where only the last move is wrong.
- **Comparing squares that touch in the grid.** Ask which two squares step 0 and step 1 are on. Those are the ones to compare.

## Prerequisites

- Reading a grid by row and column.
- Storing a value in a list at a position you work out.
- The absolute difference of two numbers.
