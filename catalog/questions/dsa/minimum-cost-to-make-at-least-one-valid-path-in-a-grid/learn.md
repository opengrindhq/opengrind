## Pattern

0-1 BFS: the cheapest route when every move costs 0 or 1, using a double-ended queue.

## Key insight

Take off the cheapest waiting cell, at cost d. A free move gives cost d, so it joins the front. A paid move gives d + 1, so it joins the back. The line stays in order of cost with no sorting, so the first time a cell comes off, its cost is final.

## Questions that lead there

1. Show `question`. What does it cost to leave a cell along its arrow? And in any other direction?
2. Must the cheapest route only go right and down? Follow the green cells.
3. How would you find the cheapest cost to every cell with no cleverness at all? What if we try every move out of every cell, again and again?
4. How far does a cost travel in one round? What would one long winding free route do to that?
5. Suppose we take cells from a plain queue instead. Show `plain-queue`, then step through it. Which cell comes off too early?
6. In what order should cells come off, so that each cost is already final?
7. The cheapest waiting cell has cost d. What cost can a free move from it give? And a paid move?
8. So where in the line can each of them join, with no sorting? Show `free-first`, then step through it.
9. The end first gets cost 2 there. Why must we not stop at that moment?
10. One entry comes off for a cell that was already taken. Why does it do no harm?

## Traps

- **Adding every move to the back.** Ask: "Is the cell at the front always the cheapest one waiting?" Let them run `trap-fewer-hops-higher-cost`.
- **Only going right and down.** Ask: "What if the only free arrow leads up?" Let them run `trap-requires-left-up`.
- **Fixing a cost when the cell is first reached.** A free move may still make it cheaper before it comes off. Let them run `winds-back-up`.
- **Checking the whole grid again each round.** It gives the right answers, but too slowly. Let them run `large-snake`.

## Prerequisites

- Breadth-first search with a queue.
- Reading a grid as cells with up to four neighbours.
- A double-ended queue: adding and removing at both ends takes constant time.
