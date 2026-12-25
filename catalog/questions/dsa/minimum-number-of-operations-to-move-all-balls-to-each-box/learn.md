## Pattern

Find the answer for one position in full, then update it as the position moves one step. The update needs only a count of what is on each side.

## Key insight

When the target moves one box to the right, every ball behind it walks one step more, and every other ball walks one step fewer. So the new cost is the old cost plus the balls behind, minus the balls in the target box or ahead. Both counts change by at most one per step.

## Questions that lead there

1. Show `question`. For one target box, how far does each ball walk? Does one ball's walk depend on another?
2. How would you get every answer with no cleverness? Show `every-walk`, then step through it.
3. How many walks is that for 2,000 boxes that all hold balls?
4. Read down one column of the grid. How does each walk compare with the one above it?
5. Show `one-shift` at the first target. If the target moves one box right, which balls walk further, and which walk less?
6. The target lands on a box with a ball. Did that ball's walk grow or shrink? Now show the shift, then the change.
7. Which two numbers do you need to update the cost? When the target moves on, which single box changes sides?
8. Where does the first cost come from? Show `two-counts`, then step through it.
9. What if box `i - 1` is counted after `left` is used? Show `late-count`, then step through it.

## Traps

- **Counting the ball just behind too late.** Ask: "The ball in the box you just left, is it ahead or behind now?" Let them run `two-touching`.
- **Counting the target box's own ball as behind.** Ask: "The target has just reached that ball. Did its walk get longer or shorter?" Let them run `ends-hold-balls`.
- **Missing a ball in the first box.** Ask: "Does your loop over the balls look at the first box?" Let them run `ball-at-start`.
- **Forgetting that a walk is never negative.** Ask: "What does the target's index minus the ball's index give when the ball is ahead?" Let them run `one-ball-inside`.

## Prerequisites

- The distance between two positions, as an absolute difference.
- A count kept up to date while walking along a list.
