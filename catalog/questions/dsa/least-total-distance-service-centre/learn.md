## Pattern

Improve a guess step by step. When the total has a single lowest value, a spot that no small move can improve is the best.

## Key insight

Every customer pulls the centre equally hard, near or far. Weights of 1 divided by distance make an average with equal pulls, so moving to it again and again usually settles on the best spot. Check each customer's own spot too.

## Questions that lead there

1. Show `question`. If the centre were at one of these customers, how would you work out the total?
2. Walk along a straight line past one customer. What does the distance to them do? What does the sum for all of them do?
3. You know the totals at two spots on that line. Which part of the line can you drop?
4. How do you use that when there is an x and a y? Show `narrow`, then step through it.
5. Why drop only the outer third, and not the middle as well?
6. Show `pulls` at its first place. What happens to the total if the centre moves 1 to the left?
7. So does a customer who is farther away pull harder? Show the other two places.
8. In a plain average, who pulls harder? What could you divide by to make the pulls equal?
9. After one move the distances are different. What do you do next? Show `settle`, then step through it.
10. What goes wrong when the centre is exactly on a customer?
11. When is it safe to stop?

## Traps

- **Returning the total at the average.** Ask who drags the average. Let them run `lopsided-cluster`: it gives 13.33, and the best is 10.
- **Weighting by distance, not by 1 divided by it.** Ask which customer should count for more. Let them run `outlier`.
- **Dividing by zero.** The centre can start on a customer. Let them run `star`.
- **Trusting only the last centre.** Ask what the skip does when that customer is the best spot. Let them run `heavy-spot`: it gives 1,500, and the best is 100.
- **Stopping after a fixed few rounds.** Ask how they know the centre has settled. Let them run `example-4` with four rounds, then `example-3` with 100.
- **Trying only whole-number spots.** Let them run `outlier`, where the best spot has fractions.
- **Dropping the middle third too.** Let them run `example-4` with the narrowing search.

## Prerequisites

- Distance between two points, as the square root of the squared differences added up.
- Averages, and averages with weights.
- A loop that stops when a value no longer changes.
