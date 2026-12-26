## Pattern

Fix the line with the first two points, then test every later point against it.

## Key insight

Repeat one step `dx` times and the other `across` times, and both walks go equally far across. They are on one line exactly when they also end equally high: `dx × up == dy × across`. Nothing is divided, so a vertical line needs no special case.

## Questions that lead there

1. Show `question`. How many points does it take to fix a line?
2. If one line holds all the points, which line must it be? So what is left to check for each later point?
3. The step to the second point is 3 across and 1 up. The step to a later point is 6 across and 4 up. Why can't you compare them as they are?
4. How could you make both steps go equally far across, without dividing? Show `same-reach` at its start, then step through it.
5. What does it mean when the two walks end on the same spot? And when they don't?
6. Which points do you have to test? Show `every-point`, then step through it. What would you have answered after the third point?
7. What is `dx` when the line goes straight up? Show `vertical`. Does the test still work, and which points does it turn away?
8. What does your loop do when there are only two points?

## Traps

- **Checking only a few points.** Ask what happens to the points after the third. Let them run `bent-at-end`.
- **Treating a vertical line as not straight, or dividing by zero there.** Ask whether a line straight up is straight. Let them run `vertical-line`.
- **Starting the loop one point late.** Ask which point never gets checked. Let them run `skipped-third`.

## Prerequisites

- Coordinates, and the step from one point to another.
- Multiplying and comparing integers, negative ones too.
