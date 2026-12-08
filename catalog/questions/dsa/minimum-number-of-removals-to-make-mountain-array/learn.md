## Pattern

Solve each side of a split point separately, save the answers, then combine them at every split point.

## Key insight

A mountain has a top. Everything left of the top is a strictly rising run that ends there, and everything right of it is a strictly falling run that starts there. So the best mountain for a given top is the longest rising run on the left plus the longest falling run on the right, minus one for the top. Those runs can be saved once for every position, and the rising ones can be found fast by keeping the smallest tail for each length.

## Questions that lead there

1. What must the values left of the top look like? What about the values right of it?
2. Can the left and right sides be solved on their own?
3. For one top, how many times do you redo work that you did for a neighbouring top?
4. If two equal values sit next to each other, can both stay on one slope? Why not?
5. For a new value, which saved tail does it replace, and what does its position tell you?

## Traps

- **Keeping every smaller value on both sides.** Ask: "Does the left side still climb if it dips?" Let them run `keep-smaller-trap`.
- **Letting equal values count as a slope.** Ask: "Can both 6s stay in one mountain?" Let them run `plateau-trap`.
- **Using a top at the very end of the list.** Ask: "Can a mountain top be the last value?" Let them run `top-at-the-start`.

## Prerequisites

- Arrays, and reversing them to work from the other end.
- Binary search over a sorted list.
- Dynamic programming over positions, saving answers instead of recomputing them.
