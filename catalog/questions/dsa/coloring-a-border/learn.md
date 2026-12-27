## Pattern

Walk a group of squares outward from one square, decide something about each, and change the grid only after every decision is made.

## Key insight

A square is on the border when fewer than four of its sides have the group's color. Painting changes those colors, so write the border squares on a list and paint them after the walk.

## Questions that lead there

1. Show `question`. Which squares were painted, and which one in the block was not? Why?
2. How can you find every square of the group, starting from just one of them?
3. Pick the top left square. What is on each of its four sides?
4. Now the middle square. What is on its four sides? So how do you tell inside from border?
5. The walk already looks at all four sides of each square. What else can that look tell you?
6. Suppose you paint a border square right away. Who looks at it later, and what do they see? Show `paint-early`, then step through it to the middle square.
7. What has to be finished before the first square is painted? Show `walk`, then step through it.
8. What if the new color is the same as the old one? Does the walk still end?
9. How many times can one square join the queue? What does that say about the cost?

## Traps

- **Painting while walking.** Ask: "What does the middle square see on its sides by the time you reach it?" Let them run `paint-walk-trap`.
- **Checking only the edge of the grid.** A square beside another color is on the border too. Let them run `ring-with-middle`.
- **Painting every square of that color.** A separate group must stay as it was. Let them run `checker-start`.
- **Joining squares that touch at a corner.** Only a shared side counts. Let them run `diagonal-pair`.

## Prerequisites

- Reading a grid by row and column, with checks for its edges.
- A queue, and a way to mark squares as seen.
