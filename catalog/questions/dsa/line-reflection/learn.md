## Pattern

A symmetry check: the outermost points fix the one possible line, then a hash set answers whether each point's mirror is there.

## Key insight

A flip must swap the furthest left x and the furthest right x. Their sum fixes the line, so each point needs only one lookup.

## Questions that lead there

1. Show `question`. If the line were drawn for you, how would you check it?
2. Take the first point. Where could a flip send it? So how many lines are worth trying? Show `every-line`, then step through it.
3. A point is at x and the line is known. What do the point's x and its mirror's x add up to?
4. What is the most work this could do for 10,000 points?
5. The first point could land in many places. Which points have only one place to go? Show `outer-points`, then step through it.
6. What would go wrong if the furthest left point landed short of the furthest right one?
7. So how many lines are left to check? Show `one-line`, then step through it.
8. Where does a point on the line land?
9. If one mirror is missing, is there any other line to try? Show `wrong-height`, then step through it.

## Traps

- **Comparing only x values.** Ask: "Does a mirror keep its height?" Let them run `late-height-miss`.
- **Using the first and last points in the list.** Ask: "Is the list in order of x?" Let them run `unordered-axis`.
- **Rounding the line down to an integer.** Ask where the line is when the ends are 0 and 5. Let them run `example-3`.
- **Demanding a different partner for every point.** Ask what a point on the line needs. Let them run `single-point`.

## Prerequisites

- A set, and asking whether it holds a value in about one step.
- Points on a plane, with x across and y up.
