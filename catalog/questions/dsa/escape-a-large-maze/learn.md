## Pattern

Breadth-first search with a limit on the cells seen, run from both ends.

## Key insight

A few walls can close in only a small area. So a search that has seen more cells than that is in the open. If neither end is closed in, the two ends are connected.

## Questions that lead there

1. Show `question`. What would have to be true for the answer to be no?
2. With no cleverness at all, how would you find out whether you can get there? Show `spread`, then step through it.
3. The target was one step away. How many cells did the search see? What if the target were 1,000 steps away?
4. The grid is huge. What in this question is small?
5. You have four walls. Where would you put them to close in the most cells? Show `most-room` up to the walls.
6. Look at the lowest wall. How many open cells are in its row? How many can the next row up have? Show the counts. Could it have two more? Show the wall too far right, then the total.
7. What does the same sum give for 200 walls?
8. So what do you know once a search has seen 20,000 cells?
9. And what do you know if the queue runs dry before that? Show `closed-in`, then step through it.
10. Swap the two ends. What does the search from the start tell you now, and what does it leave open? Show `both-ends`, one stage at a time.
11. Both searches pass 20,000 cells and never meet. Why is the answer still yes?

## Traps

- **Searching from the start only.** Ask: "Your search got out into the open. What does that say about the target?" Let them run `target-in-pocket`.
- **Forgetting the edges of the grid.** Ask what stops a step up from row 0. Let them run `pocket-of-three`.
- **A limit that is too small.** A square ring of 200 walls holds 2,401 cells, so 2,500 can look safe. Ask whether another shape holds more. Let them run `diamond-pocket`.
- **Returning false at the limit.** Passing the limit means this end is open, not that the target is out of reach. Let them run `empty-open`.

## Prerequisites

- Breadth-first search on a grid, with a queue and a set of seen cells.
- A hash set, to ask quickly whether a cell is blocked or seen.
- The sum 1 + 2 + … + n.
