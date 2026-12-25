## Pattern

Depth-first search with backtracking on a grid: follow one walk to its end, then undo its last step and try the next way.

## Key insight

A mark means "on this walk now". Mark a cell on the way in and unmark it on the way out, so that every other walk can use it. The most gold from a cell is its own gold plus the best of its ways on.

## Questions that lead there

1. Show `question`. Can the tinted walk do better? What stops a walk from going back for the gold it left?
2. In a grid with 5 and 2 on top and 4 under the 5, where would you start? What do you collect from the 5, and what from the 2?
3. So can you tell a good start, or a good step, from the gold beside you? What is left to do, with at most 25 gold cells?
4. If you knew the most gold each way on gives, what is the most from this cell? Show `every-walk`, then step through it.
5. Each walk copies a set of its cells at every step. How many walks are being followed at any one time? Then how many sets do we need?
6. If all walks share one grid of marks, what must happen when a walk steps back? Show `mark-and-free`, then step through it.
7. Stop when the second start reaches the 5. Why is it free, when the first search used it?
8. What would happen if marks stayed on? Ask for a guess, then show `never-freed` and step through it.
9. How many ways on can a cell have once the walk has come in? What does that say about the time?

## Traps

- **Taking the richest neighbour.** Ask: "What does the richest neighbour lead to?" Let them run `greedy-trap`.
- **Never unmarking.** Ask: "The walk has left this cell. Who else may need it?" Let them run `greedy-trap`.
- **Starting only at the richest cell.** Ask: "What if the richest cell is in the middle of the best walk?" Let them run `three-cells`.
- **Walking through empty cells.** Ask: "May the walk cross a cell with no gold?" Let them run `two-clusters`.

## Prerequisites

- Recursion, and using what a call returns.
- Walking a grid up, down, left and right, and checking that a cell is inside it.
