## Pattern

Look at the last move. Work out which numbers it can leave on top, then keep the largest.

## Key insight

The last move either puts a number back or uncovers the next one. Putting back uses a move, so the number taken off by the last move is lost. Every number above it can be put back.

## Questions that lead there

1. Show `question`. What can the first move be? What can the second be?
2. How would you find the answer with no cleverness at all? Show `every-play`, then step through it.
3. What happens to the number of choices as more numbers are set aside?
4. Show `when-on-top` with its blank grid. When is the first number of the pile on top? What about after exactly one move?
5. Fill in the third number the same way. How many moves uncover it, and how many put it back? Step to every number.
6. Read down the column for 4 moves. Which numbers can be on top, and which one is lost?
7. If the last move puts a number back, how many moves were left for taking numbers off?
8. If the last move takes a number off, which number is uncovered? Show `two-ways`, then step through it.
9. Why can't the 9 in that pile end on top? Show `too-late` for a smaller case.
10. What changes when there are more moves than numbers? Step `when-on-top` to its last column.
11. How would you use up one spare move? What if the pile has only one number? Show `lone-pile`.

## Traps

- **Putting back the number the last move took off.** Ask: "How many moves does it take to take that number off and put it back?" Let them run `last-removed`, then show the picture of the move that comes too late.
- **Forgetting that taking off can uncover the answer.** Ask what is on top after one move. Let them run `one-move`.
- **Treating a one-number pile like any other.** Ask what the pile looks like after each move. Let them run `lone-odd`.
- **Moves equal to the length.** Ask which number is taken off last, and whether any number is uncovered after it. Let them run `k-equals-length`.

## Prerequisites

- Reading a list from the front and finding the largest number in part of it.
- Checking small cases by hand before writing a general rule.
