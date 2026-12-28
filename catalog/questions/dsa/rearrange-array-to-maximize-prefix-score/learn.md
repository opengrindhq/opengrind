## Pattern

Greedy after sorting: put the largest values first, then count along the running totals.

## Key insight

The running total after some number of values is largest when that many of the largest values come first. The three largest are the two largest and one more. So one order makes every running total as large as it can be.

## Questions that lead there

1. Show `question`. How does the 1 at the end of the second row come about? Which totals count?
2. How would you find the best score with no cleverness at all? Show `every-order`, then step through it.
3. In that picture, some orders have a running total of exactly zero. Does it count?
4. How many orders are there for 12 values?
5. At the last step, compare the blue row with the others, one column of totals at a time. What do you notice?
6. Look at one place only. What decides the running total after three values? Show `one-place` at its first stage.
7. Which waiting value would you swap in, and for which one? Step to the swap. When does no swap help any more?
8. Which values give the largest total after two? How do they compare with the best three?
9. So can one order be best at every place? Show `every-place`, then step through it.
10. The total after four values is below zero there. Could another order make it positive?

## Traps

- **Adding the smallest values first.** Ask what the first running total is. Let them run `smallest-first-trap`.
- **Counting only the positive values.** Ask whether a total can stay positive after adding a negative value. Let them run `example-1`.
- **Counting a total of zero.** Ask what the rule says about zero. Let them run `pair-of-dips`.
- **Keeping the order given.** Ask whether the statement lets them move values. Let them run `big-then-small`.
- **Sorting numbers as text in JavaScript.** Ask how the default sort compares −5 and −3. Let them run `example-2`.
- **A 32-bit total.** Ask how large the total gets with 100,000 values of a million each. Let them run `large-all-max`.

## Prerequisites

- Running totals: each one is the total before it plus one more value.
- Sorting an array, and what it costs.
