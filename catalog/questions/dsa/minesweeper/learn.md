## Pattern

A flood fill on a grid: open cells outward from one start, with a queue of cells still to open (breadth-first search).

## Key insight

A blank has no mine around it, so every cell around it is safe to open and the reveal goes on. A digit has a mine beside it, so the reveal stops there.

## Questions that lead there

1. Show `question`. How many cells touch the clicked one, and does any of them hold a mine?
2. What are the only three things a click can do to the clicked cell?
3. Show `rule` up to the first board. The cell has no mine around it. What does that tell you about the cells around it?
4. Now show the second board. Which mine does the top middle cell touch, and where? Should the cells around it open too?
5. After a blank opens, several cells wait for their turn. How would you remember them?
6. Show `spread`, then step through it. At which steps does the queue grow, and why only there?
7. Stop when row 1, column 1 is in the queue twice. How did it get there twice, and what should happen the second time?
8. Would the final board change if the cells came off in another order?
9. What goes wrong if you look only above, below, left and right? Show `sides-only`, then step through it.
10. How many times can one cell be opened? So how does the work grow with the board?

## Traps

- **Leaving out the corners.** Ask how the top middle cell touches the mine. Let them run `diagonal-only-mine`.
- **Forgetting the clicked mine.** Ask what their loop does when the first cell is an `M`. Let them run `one-mine-cell`.
- **Letting a digit spread the reveal.** Ask what a digit tells you about the cells around it. Let them run `single-digit-blocks`.
- **Opening a cell again when it comes off a second time.** The board still comes out right, but the work explodes. Let them run `open-field`.
- **Recursing on a big empty board.** Ask how deep the calls can nest on a 50 by 50 board with one mine, against Python's default limit of 1,000. The tests here raise that limit, so running `open-field` won't show it.

## Prerequisites

- Reading a grid by row and column, and staying inside its edges.
- A queue: cells join at the back and leave from the front.
