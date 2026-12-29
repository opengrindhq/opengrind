## Pattern

Dynamic programming over subsets. A state is the set of values placed so far and the value placed last. The set is stored as a bitmask.

## Key insight

The cheapest way to finish the loop depends only on which values are placed and which one is last. The order of the earlier ones changes only what is already paid. So each state is solved once, from the full set down.

## Questions that lead there

1. Show `question`. How is the cost of the step from 2 to 3 worked out? What about the last step?
2. This loop takes the cheapest step each time. Can you find a loop that costs less than 4?
3. How would you find the cheapest loop with no cleverness at all? Show `every-order`, then step through it.
4. From the third order on, why does nothing new turn up? So which value can we always start with?
5. How many orders are left for 14 values?
6. Two half-built loops have placed the same values and end on the same one. What can differ in how they finish?
7. So what is the least you must remember about a half-built loop?
8. Show `cheapest-finish`. What does the top row still have to pay?
9. Step to the first row filled. Why do both sums use the same orange box?
10. Why are the boxes a row needs always ready?
11. The last box gives a cost, not a list. How could you get the list back? Show `read-order`, then step through it.
12. At the first step two values fit. Why take the smaller?
13. How could one number stand for a set of values, so it can index the table?

## Traps

- **Always taking the cheapest next step.** Ask: "What does that free step cost you later?" Let them run `greedy-trap-six`.
- **Leaving out the step home.** Ask what is still to pay when every value is placed. Let them run `tie-greedy-trap`.
- **Rebuilding with any value that keeps the cost.** Ask which of two equal loops the question wants. Let them try the largest first on `example-1`.
- **Turning the step cost round.** The gap is between the value we leave and the number at the value we go to. Let them swap the two and run `example-1`.

## Prerequisites

- Setting and testing single bits of a number.
- Dynamic programming: solving small cases once and building on them.
- Lexicographic order of lists.
