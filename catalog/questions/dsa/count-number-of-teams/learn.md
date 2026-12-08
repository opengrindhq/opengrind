## Pattern

Count groups of three by fixing the one in the middle, then counting the choices on each side.

## Key insight

A team is decided by its middle soldier and the two soldiers around it. Once the middle is fixed, the choices on the left and on the right don't depend on each other, so the count is a product, and the whole count is a sum over the middle soldiers.

## Questions that lead there

1. How many groups of three are there for 1,000 soldiers? Could a loop over all of them finish in time?
2. Which soldier is the middle of a team that rises? What must be true of the soldiers beside it?
3. For one fixed soldier, how many choices are there on its left, and how many on its right?
4. Does the choice on the left change the choice on the right?
5. What do you get if you multiply the counts for each side, and then add over all soldiers?

## Traps

- **Only rising teams.** Ask: "What if the ratings fall along the line?" Let them run `falling-trio`.
- **Stopping one short.** Ask: "Which soldier can finish a team, and does your scan reach it?" Let them run `team-at-the-end`.
- **Swapping lower and higher.** Ask: "If the soldier on the left is the higher one, which kind of team does that make?" Let them run `twelve-mixed`.

## Prerequisites

- Nested loops over indices, and how many groups of three there are.
- Counting with a single pass, and multiplying independent choices.
