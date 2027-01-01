## Pattern

Greedy scan: walk from the left, deal with the first thing that needs it in the way that reaches furthest, and jump past what that settles.

## Key insight

Everything before the first X is already O. So the move that covers it should start on it, where it reaches furthest right and wastes nothing.

## Questions that lead there

1. Show `question`. What does one move change, and what does it leave alone?
2. Look at the first X. Must some move cover it? How many different moves could?
3. Does it matter which move we make first?
4. How would you find the fewest moves with no cleverness at all? Show `every-cover`, then step through it.
5. What happens to that tree when the string is 1,000 letters long?
6. Show `three-starts`, one placement at a time. What does starting early gain? What does starting late miss?
7. So where should the move start, every time?
8. After that move, which is the first cell that could still hold an X?
9. Show `walk`, then step through it. Why does the walk never stop at cell 3?
10. The last X is on the last cell. Where does its move really sit, and does the count change?

## Traps

- **Dividing the number of Xs by three.** Ask: "Can one move reach both ends of `XOOX`?" Let them run `gap-trap`.
- **Stepping one cell after a move.** The same move is then paid for again at the next X under it. Let them run `all-x-nine`.
- **Cutting the string into fixed blocks of three.** A move can start anywhere, so Xs in two blocks can share one. Let them run `example-3`.
- **Stopping the scan where the last move can start.** An X in the last two cells is then never read. Let them run `x-at-end`.

## Prerequisites

- Reading a string one position at a time with a `while` loop.
- Moving the position by more than one cell in a step.
