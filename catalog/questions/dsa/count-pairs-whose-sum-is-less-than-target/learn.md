## Pattern

Sort the array, then move two ends inward, settling a whole group of pairs with each sum.

## Key insight

In sorted order, the number at right is the largest partner left has. So when their sum is below the target, every partner of left gives a sum below it, and all `right - left` pairs count at once. When the sum is not below the target, every partner of right fails in the same way.

## Questions that lead there

1. Show `question`. Which pairs add up to less than the target here? Does a sum equal to it count?
2. How would you count them with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs do 50 numbers have? How many does one sum settle?
4. If you put the numbers in order, does the count change? Why not?
5. Show `sweep`, then step to its first sum. It equals the target, and left is the smallest partner right has. Can right be in any pair that counts?
6. Step once more. This sum is below the target, and right is the largest partner left has. What about left's other partners?
7. So how many pairs does that one sum count? How do you get the number from the two positions?
8. Step to the end. How many sums settled the six pairs?
9. Why is no pair missed, and none counted twice?
10. Show `one-per-sum` and step through it. Which pairs turn red, and why does no later step count them?

## Traps

- **Counting a sum equal to the target.** Ask: "Is 5 less than 5?" Let them run `duplicates-trap`.
- **Adding one per step.** Ask: "How many partners did left have when you moved it?" Let them run `one-step-trap`.
- **Moving left when the sum is too large.** Ask: "Which number can no longer be in a pair that counts?" Let them run `example-1`.
- **Starting the second position at 0.** Ask: "Is a number paired with itself a pair?" Let them run `example-2`.

## Prerequisites

- Sorting an array, and what it costs.
- Two pointers moving inward from opposite ends.
- Counting the positions between two indices.
