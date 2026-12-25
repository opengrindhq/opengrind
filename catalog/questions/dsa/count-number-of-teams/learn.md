## Pattern

Count groups of three by fixing the one in the middle, then multiplying the choices on each side.

## Key insight

Once the middle soldier is fixed, the left and right choices don't depend on each other. So the number of teams around it is a product of counts, and the answer is the sum over all middle soldiers.

## Questions that lead there

1. Show `question`. What makes three soldiers a team? Do they have to stand next to each other?
2. How would you count the teams with no cleverness at all? Show `every-group`, then step through it.
3. Why is a group crossed out? How many groups would 1,000 soldiers make?
4. Show `one-middle` with only the soldiers. With rating 4 in the middle, who can stand on its left in a team going up? Who can stand on its right?
5. Does the choice on the left change the choice on the right? Now show the grid of pairs.
6. How could you get the number of teams in that grid without listing the pairs?
7. What about teams going down?
8. If you know how many on the left are lower, how do you get how many are higher?
9. Show `each-middle`, then step through it. Why do the two end soldiers get no turn?
10. Could a team be counted in two different turns?

## Traps

- **Only teams going up.** Ask: "What if the ratings fall along the line?" Let them run `falling-trio`.
- **Stopping one short.** Ask: "Which soldier can finish a team, and does your scan reach it?" Let them run `team-at-the-end`.
- **Multiplying lower by lower.** Ask: "If both neighbours are lower than the middle, do the ratings keep one direction?" Let them run `twelve-mixed`.
- **Adding the two sides instead of multiplying.** Ask: "One choice on the left, two on the right: how many teams?" Let them run `rising-and-falling`.

## Prerequisites

- Nested loops over positions in a list.
- Multiplying the number of choices when one choice doesn't affect the other.
