## Pattern

A shortest-path search where the nodes are the places a moving thing can stop, and each link costs the distance it moves.

## Key insight

Take the waiting stop with the smallest distance. Any other way to it goes through another waiting stop, at least as far away, and rolls only add cells. So its distance is final.

## Questions that lead there

1. Show `question`. Roll left from the start. Where does the ball stop, and how many cells did it cover?
2. On which cells does the ball ever get to choose a direction?
3. What does the question count: rolls or cells?
4. What if you take the stops in the order you find them, and write each distance once? Show `first-kept`, then step through it.
5. At the first step, why does the end cell get no distance?
6. At the sixth step, the search finds a shorter way to the end cell. What should it do with the 8?
7. If a distance can fall, when is it safe to say it won't fall again?
8. Which waiting stop could no other waiting stop improve? Show `smallest-first`, then step through it.
9. At the fifth step the end cell has a distance. Why not return it now?
10. When do you know the answer is -1?
11. How many stops can there be, and how many cells can the four rolls from one stop cross? What does that make the cost?

## Traps

- **Counting rolls.** Ask what a long roll costs compared with a short one. Let them run `far-end`.
- **Stopping at the destination on a pass.** Ask whether the next cell is a wall. Let them run `rolls-past`.
- **Keeping the first distance.** Ask whether a later way can cover fewer cells. Let them run `two-ways`.
- **Returning when the destination first gets a distance.** Ask which stops are still waiting, and how near they are. Let them run `two-ways`.

## Prerequisites

- Searching a graph, and a grid as rows and columns.
- A heap that hands back its smallest item.
