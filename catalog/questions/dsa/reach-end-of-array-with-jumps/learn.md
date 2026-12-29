## Pattern

Search a graph whose nodes are cells and whose links are moves. Mark each cell the first time a move lands on it.

## Key insight

The moves out of a cell depend only on where it is, not on how you got there. A second visit can find nothing new, so each cell needs one visit at most.

## Questions that lead there

1. Show `question`. From a cell, which three cells might you land on? Which of those landings aren't allowed?
2. What if you always go forward, and jump whenever you can? Show `never-back`, then step through it.
3. Where does that walk get stuck, and which move would have saved it?
4. So all three moves matter. If you follow every route, what could make one go on forever?
5. When you come back to a cell, can its three moves land anywhere they didn't land before?
6. So how many visits does each cell need, and what must you remember to stop at that?
7. Show `walk`, then step through it. At cell 2, why isn't cell 3 added again?
8. What if there is no way to the end? When is it safe to say false? Show `runs-out`, then step through it.
9. How many times can one cell join the waiting line, and how much work is it when its turn comes?

## Traps

- **Never stepping left.** Ask: "You jumped, and nothing ahead is safe. Is that the end?" Let them run `back-step-trap`.
- **No marks.** Ask what happens when a step right is followed by a step left. Let them run `blocked-end`: without marks it never ends.
- **Jumps past the right end.** Ask what the code reads when the jump is longer than the row. Let them run `big-jump-row`.
- **A step left from cell 0.** Ask what the code reads at index -1. Python reads the last cell, so the last cell gets a mark too early. Let them run `jump-lands-on-end`.

## Prerequisites

- Lists and indexing.
- A queue: add at the back, take from the front.
