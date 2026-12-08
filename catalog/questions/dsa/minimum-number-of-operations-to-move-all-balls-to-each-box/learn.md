## Pattern

Find the answer for one position, then update it as the position moves one step.

## Key insight

Moving the target one box to the right changes the total by a count of balls: the balls on the left each take one more step, and the balls on the right each take one fewer. Those counts change by one at a time, so the total can be updated in constant work per box.

## Questions that lead there

1. For one target box, how far does each ball walk? Does one ball's walk depend on another?
2. How would you work out the cost for box 0 directly?
3. When the target moves one box right, which balls get closer and which get farther?
4. How many balls are on each side of the target, and how does that count change from one box to the next?
5. Can you update the cost with that change instead of adding up every ball again?

## Traps

- **Ball just behind the target.** Ask: "The ball in the box before the target, is it on the left or the right?" Let them run `two-touching`.
- **Ball at the start.** Ask: "Does your loop look at box 0?" Let them run `ball-at-start`.
- **Ends holding balls.** Ask what the cost of the first and last box is when both end boxes hold balls. Let them run `ends-hold-balls`.

## Prerequisites

- Absolute differences between positions.
- Running counts while walking a list.
- Writing the cost for one position and then updating it.
