## Pattern

Search a graph whose nodes are the places a moving thing can stop, and whose links are single moves. Mark a place when a move ends on it.

## Key insight

The ball only gets a choice where a roll has ended. So search the start and those cells, and leave out the cells it only rolls over. Each one needs trying once.

## Questions that lead there

1. Show `question`. From the start, where does the ball stop after one roll down? And after one roll right?
2. What happens if you forget the rolling and walk one cell at a time? Show `one-cell`, then step through it.
3. On its last step, why can't the ball stop where the walk is standing?
4. So on which cells does the ball ever get to choose a direction?
5. How many next stops can one stop have, and what does that remind you of?
6. Show `stops`, then step through it. At the second step, why does the end cell get no mark?
7. At the third step nothing is added. Why is that safe?
8. Which roll finally stops on the end cell?
9. When do you know it's safe to say false? Show `never-stops`, then step through it.
10. How many stops can there be, and how long can one roll be? What does that make the cost?

## Traps

- **Counting a cell the ball rolls over.** Ask whether the next cell is a wall. Let them run `rolls-past`.
- **Marking the cells a roll passes.** Ask whether the ball can come back and stop on one of them. Let them run `turn-to-stop`.
- **Rolling one cell too far.** Ask which cell the ball is on when the loop ends: the wall, or the cell before it. Let them run `tight-pair`.
- **No marks at all.** Ask what the ball does between the two ends of a corridor. Let them run `corridor-middle`: without marks it never ends.

## Prerequisites

- Searching a graph with a set of nodes already seen.
- A grid as rows and columns, and the four directions from a cell.
