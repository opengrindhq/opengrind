## Pattern

A graph search where the nodes are the places a moving object can stop, and each edge is one slide until a wall.

## Key insight

The ball's state is where it rests, not every cell it passes. Each roll ends at a wall, so the resting places are few and easy to search. Rolling over a cell does not count as stopping on it.

## Questions that lead there

1. Where can the ball be after one roll? Where after two?
2. If the ball rolls over the destination, has it stopped there?
3. Which cells can the ball actually come to rest on?
4. What does one roll have in common with the edge of a graph?
5. How do you make sure each resting place is searched once?

## Traps

- **Counting a passed cell.** Ask whether the ball stops there. Let them run `rolls-past`.
- **Marking the passed cells as seen.** Ask whether a cell the ball rolls across can still be a stop. Let them run `turn-to-stop`.
- **Walking one cell at a time.** Let them run `rolls-past`, which is the same bug seen from the other side.

## Prerequisites

- Breadth-first or depth-first search over a graph, with a seen set.
- A grid as a graph, with four neighbours per cell.
