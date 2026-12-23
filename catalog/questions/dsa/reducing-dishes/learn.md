## Pattern

Greedy over sorted items: add the best one left while it still raises the total.

## Key insight

Putting a dish in front moves every chosen dish one time later, so each counts once more. The total changes by the sum of the chosen ratings, the new one included. Add dishes from the highest rating down while that sum is above zero.

## Questions that lead there

1. Show `question`. If these dishes are chosen already, in what order should they be served?
2. Could it ever help to serve a dish rated below zero?
3. How would you find the best choice without a trick? Take the dishes from lowest rating to highest. What are the two choices for each?
4. What do you need to know about the dishes before it? Show `best-for-count`, then step through it.
5. Why is the largest number in the last row the answer, and not the last cell?
6. Now build the meal from the other end. You have some dishes, and you put one more in front. What happens to the score of each of the others?
7. So how much does the total change? Show `one-more-row`, then step through it up to the dish rated -1.
8. That dish is rated below zero. Why did the score still rise?
9. Which dish should go in next, and when do you stop? Step to the end.
10. Why is it safe never to look at the dishes after that?

## Traps

- **Skipping every dish rated below zero.** Ask what a bad dish does to the good ones served after it. Let them run `negative-boost-trap`.
- **Serving every dish.** Ask whether a dish can cost more than it gains for the others. Let them run `discard-heavy-negative-trap`.
- **Every rating is negative.** Serving nothing scores 0. Let them run `single-negative`.
- **Filling the row of best scores from left to right.** The same dish gets served more than once. Let them run `discard-heavy-negative-trap`: it returns 18 instead of 7.

## Prerequisites

- Sorting a list.
- Keeping a running sum in one pass.
- For the first approach, a table of best answers for smaller cases.
