## Pattern

Counting arrangements on a line: first with a table of smaller counts, then by matching each arrangement to a plain choice of slots.

## Key insight

Move the i-th segment from the left right by i minus 1. Two ends that shared a point become neighbours, so all 2k ends are now different. Every choice of 2k slots out of n plus k minus 1 is exactly one set of segments, so counting sets means counting choices.

## Questions that lead there

1. Show `question`. What is the difference between touching and overlapping?
2. For k equals 1 on four points, how many segments are there?
3. If you draw from left to right, where may the next segment start? Show `every-set`, then step through it.
4. In the last four sets, what is the same each time? What does the rest of the drawing depend on?
5. Say you know the counts for fewer segments and fewer points. How do you split the sets by what happens at the last point? Show `table`, then step through it.
6. Which blue cells count the sets that touch the new segment?
7. Suppose touching was not allowed. Which points would you pick, and how many? What goes wrong here?
8. What could you do to the later segments so that a shared point becomes two? Show `moved`, then step through it.
9. How many slots are there now, and why can every choice of 2k of them be turned back into a set?
10. How do you count those choices without listing them? Show `choices`, then step through it.

## Traps

- **Forbidding touches.** Counting sets of 2k different points leaves out every touch. Ask: "On five points, can 0 to 2 and 2 to 4 both be drawn?" Let them run `touching-pair`.
- **Off by one in the slots.** Ask: "How far does the last segment move, and where can its right end land?" Let them run `three-in-a-row`.
- **Forgetting the modulo.** Ask: "How big is the count for a thousand points and two segments?" Let them run `thousand-pair`.

## Prerequisites

- Filling a table where each cell uses cells already filled.
- Combinations: the number of ways to pick some items out of a set, and Pascal's rule.
- Taking a remainder after each addition.
