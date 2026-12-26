## Pattern

0/1 knapsack: dynamic programming over how many walls are covered, with each wall paid for at most once.

## Key insight

A paid wall covers itself plus one more wall for each unit it takes. Two sets that cover the same number of walls need the same help from the walls still to come, so only the cheaper one is worth keeping.

## Questions that lead there

1. Show `question`. If you pay for wall 1 only, what can the free painter finish in that time?
2. So how many walls does one paid wall cover in all? When does a set of paid walls work?
3. How would you find the cheapest set with no cleverness at all? Show `sets`, then step through it.
4. Two of the crossed-out sets cover the same number of walls. Would you ever want the dearer one?
5. So what do you need to remember about all the sets tried so far? Show `counts` at its start.
6. A new wall can be paid or not. What does each choice do to the costs so far? Step through `counts`.
7. What should happen when a set covers more walls than there are?
8. Each row reads only the one before it. Could a single row do? Which count should we visit first? Let them guess, then step through `down`.
9. How many steps is that for 500 walls?

## Traps

- **Leaving out the paid wall itself.** Ask how many walls get painted while the paid painter works for 2 units. Let them run `own-slot-trap`.
- **Buying the lowest cost per wall covered.** Ask whether the first buy can turn out to be wasted. Let them run `greedy-trap`.
- **Visiting the counts from low to high.** Ask which wall made the cost they just read. Let them run `example-4`, which then returns 2.
- **Keeping only exact counts.** Ask what counts are possible when every wall takes 1 unit. Let them run `decreasing-cost`.

## Prerequisites

- Lists and nested loops.
- Trying every subset of a short list.
- Keeping the smallest value seen so far.
