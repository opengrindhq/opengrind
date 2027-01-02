## Pattern

Breadth-first search on a graph nobody hands you. Each cell is a node, and each knight move is an edge.

## Key insight

Cells leave the queue in order of their numbers. So the first number a cell gets is its fewest moves, and no cell needs a second visit.

## Questions that lead there

1. Show `question`. Which two axes does each blue cell use? How many cells can one move reach, with the layers below N counted too?
2. How would you find the answer with no cleverness at all? How many routes of two moves could there be?
3. Two routes end on the same cell, one after 2 moves and one after 4. Is the longer one worth going on from?
4. So what would you write on a cell, and when would you write it?
5. Show `spread`, then step until the start has no moves left. Which cells have a 1? Is the target one of them?
6. Which cell should we move from next, so that no 2 is written before every 1?
7. Step on. One move goes back to the start. Why leave its 0 alone?
8. Step to the end. How do you know that no shorter route was missed?
9. Show `flat`. What is missing from these moves?
10. The queue is empty and the target is still blank. What does that tell you?

## Traps

- **Copying the flat moves.** Ask: "Which coordinate never changes?" Let them run `corner-to-corner-3`.
- **Leaving one coordinate unchecked.** Ask: "Can the knight step off the board and come back?" Let them run `center-to-corner-3` with no check on z: it returns 3, not -1.
- **Start and target the same.** Ask: "When does the search look for the target?" Let them run `example-3`.
- **Returning 0 when nothing is found.** Ask what 0 already means. Let them run `example-2`.
- **Not numbering a cell when it joins the queue.** Ask how many times one cell can join. Let them run `near-corners-30`.

## Prerequisites

- Queues: adding at one end and taking from the other.
- Coordinates in a grid, and checking that they stay inside it.
