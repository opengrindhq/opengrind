## Pattern

0/1 knapsack with a count: for each group size, which sums can that many of the numbers make?

## Key insight

If two groups have the same average, that is also the average of the whole list. So a group of k numbers must sum to exactly k times the total, divided by n. The size alone fixes the sum.

## Questions that lead there

1. Show `question`. How would you find a split with no cleverness at all?
2. If both groups have the same average, what is the average of all the numbers together?
3. Show `splits`, then step through it. What does the last column depend on?
4. How many splits do 30 numbers have? Could you check them all?
5. For a group of k numbers, what sum does it need? Show `needs`, then step through it.
6. What does a remainder tell you about that size? Why stop at half the list?
7. Now you need k numbers with a given sum. When a new number joins a group, what happens to the group's size and sum?
8. Show `fill`, then step through it. Why is the bottom row filled first?
9. Which boxes hold the answer? Show `look-up`, then step through it.
10. The sum 3 can be made in `look-up`. Why doesn't that settle size 1?

## Traps

- **Equal sizes only.** Ask: "Must both groups have the same number of values?" Let them run `trap-halves-only`.
- **Rounding the needed sum.** Ask whether any group of whole numbers can sum to 7.67. Let them run `trap-floor-target`.
- **Equal sums.** Ask whether the groups need the same sum or the same average. Let them run `trap-sum-half`.
- **Using a number twice.** Ask what goes wrong if the small sizes are filled before the large ones. Try [0, 0, 0, 0, 1, 3]: the wrong order uses the 1 twice and says true. Step through the second number of the fill picture with that order.

## Prerequisites

- Averages, remainders and whole-number division.
- Choosing some of the items, where each one is either in or out.
