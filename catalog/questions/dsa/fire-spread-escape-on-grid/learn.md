## Pattern

Two breadth-first searches in a row: one from every burning cell at once for the fire times, then one from the person that respects them.

## Key insight

The fire doesn't depend on the person, so every fire time can be worked out first. The person then enters a cell only when the arrival is smaller than its fire time. The first escape cell to come off the person's queue is the quickest one.

## Questions that lead there

1. Show `question`. The person could go up or down. Which way works, and why?
2. What one number about a cell tells you whether the person can enter it?
3. How would you find that number for one cell, with no cleverness? Show `scan`, then step through it.
4. What does that cost when a whole row of a 400 by 400 grid is burning?
5. Does the fire change when the person moves? So when can the fire times be worked out?
6. Suppose the fire spread from one burning cell only. Which cells would get the wrong fire time? So what should be in the queue at the start?
7. Show `spread`, then step through it. Why is the first fire time a cell gets never too late?
8. Now move the person. What must be true of the arrival and the fire time? Show `walk`, then step through it.
9. Would it ever help to reach a cell later? What does the fire do in the meantime?
10. What if the arrival and the fire time are equal? Show `same-second`, then step through it.
11. When the first escape cell comes off the queue, why can't another one be quicker?

## Traps

- **Ignoring the spread.** Ask whether the fire stays where it started. Let them run `ignored-fire-trap`.
- **Stepping in as the fire arrives.** Ask who gets the cell when the arrival equals the fire time. Let them run `burn-at-arrival`.
- **Counting corners.** Ask which edge cells are not escape cells. Let them run `all-corners`.
- **Checking every burning cell each time.** It gives the right answers, but in Python it runs out of time. Let them run `fire-wall-row`.

## Prerequisites

- A queue: cells join at the back and leave from the front.
- Breadth-first search on a grid.
