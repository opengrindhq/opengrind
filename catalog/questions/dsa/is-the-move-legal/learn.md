## Pattern

Simulation on a grid: start at one cell and walk each of the eight directions, cell by cell, until something stops the walk.

## Key insight

The line starts at the new stone, so the search can start there too. Walk while the cells hold the other color. The move is legal when a walk passes at least one stone and then stops on the new stone's color.

## Questions that lead there

1. Show `question`. Which two stones are the ends of the line? What is between them?
2. One end is always the new stone. What do you know about the other end?
3. So how could you check the move with no cleverness at all? Show `possible-ends`, then step through it.
4. Why were three of the black stones ruled out? How many cells did the code read just to find the stones?
5. Now stand on the new stone and go left. What color must the first cell be for a line to start?
6. You are passing white stones. What are all the things that can stop you?
7. For each of them, is there a line or not? Show `walks`, then step through it.
8. Left passes three white stones and right passes two. Why does only right count?
9. The walk up and to the right stops on a black stone at once. Why isn't that a line?
10. How can one loop serve all eight directions? Which pair of changes must it skip?
11. What if the code looks at only the next two cells? Show `next-two`, then step through it.
12. How many cells can the eight walks read at most? What if the board were n by n?

## Traps

- **Looking a fixed distance.** Ask: "How many white stones can a line hold?" Let them run `two-stones-between`.
- **Accepting a neighbour of the same color.** Ask: "What did the walk pass before it stopped?" Let them run `example-2`.
- **Passing stones and never checking what stops the walk.** Ask: "Who closes this line?" Let them run `top-edge-no-partner`.
- **Walking on over a free cell.** Ask: "Can a line have a hole in it?" Let them run `gap-after-one-white`.
- **Forgetting the top or left edge.** Ask: "Which cell does your code read for column -1?" In Python that is the last column, so the walk goes on from the far side of the board.

## Prerequisites

- Two-dimensional arrays, with row and column numbers.
- A loop that stops at the edge of a grid.
