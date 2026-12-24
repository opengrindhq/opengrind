## Pattern

Simulation: place one unit with a short walk each way, update the levels, and repeat.

## Key insight

A unit only needs the lowest column it can reach on each side. The levels already include the water placed so far, so the same walk works for every unit.

## Questions that lead there

1. Show `question`. The water lands on one column. Why does none of it reach the empty column at the left end?
2. Forget the rest of the water. Show `two-units`. What must be true of a column before this unit will move to it?
3. The next column on the left is level with this one. Should the unit give up there, or look further? Step to see.
4. What ends the walk to the left?
5. Both sides are lower, and the right is deeper. Which one does the rule pick? Step until the unit settles.
6. Now pour a second unit. What has changed for it? Step to the end.
7. How do you do the same for all the units? Show `every-unit`, and step through it.
8. When column 5 has filled up, how does the next unit get past it?
9. Two columns are equally low. Which one gets the unit, and how does the code make sure of it?
10. How many columns can one unit's two walks visit? So what do all the units cost?

## Traps

- **Looking at the next column only.** Ask: "What if the lower column is two steps away?" Let them run `far-basin`.
- **Stopping at level ground.** Ask: "Can water flow across a column of the same height?" Let them run `far-basin`.
- **Walking on the ground heights.** Ask: "Does a column that has filled up still look like the lowest?" Let them run `water-on-water`.
- **Right before left.** Ask: "Which side does the rule pick when both are lower?" Let them run `both-sides`.
- **Going to the deeper side.** Ask: "Does the rule ever compare left with right?" Let them run `right-is-deeper`.
- **Taking the furthest of equally low columns.** Ask: "Does the best change when the next column is only as low?" Let them run `example-3`.

## Prerequisites

- Loops that move an index along a list and stop at its ends.
- Turning rules given in order into an order of checks.
