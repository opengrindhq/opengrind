## Pattern

A running total from the front of the list, and a table from each value to the lowest running total just before a start with that value.

## Key insight

A run's sum is the running total at its end minus the running total just before its start. For a fixed end, a good run can only start with a value `k` below or `k` above it. Among starts with the same value, the one with the lowest running total before it gives the largest sum, so it is the only one to keep.

## Questions that lead there

1. Show `question`. Can you find a good run? Is there one with a larger sum?
2. How would you find the best with no cleverness? Show `every-run`, then step through it.
3. How many runs is that for 100,000 values?
4. Keep one running total from the front of -5, 1, 1, -5. What is it after each value?
5. The running total at the end is -8, and before the first 1 it was -5. What does the run 1, 1, -5 sum to?
6. Fix an end with value `x`. Which values can a good run ending there start with?
7. Two starts have the same value. For the same end, which one gives the larger sum?
8. So what is the one number to keep for each value? Show `lowest-before`, then step through it.
9. When does a new start replace the one you kept? Show `first-start`, then step through it.
10. What should you return when every good sum is negative?

## Traps

- **Keeping the first start for each value.** Ask: "Could a later start with the same value give a larger sum?" Let them run `later-start-cheaper`, then show the picture of the first start and step through it.
- **Keeping the latest start.** Ask: "When a value comes up again, is the newest start always better?" Let them run `many-good-ties`.
- **Looking only for a start k below the end.** Ask: "Can a good run start with its larger value?" Let them run `reversed-gap-trap`.
- **Starting the best sum at 0.** Ask: "What if every good run has a negative sum?" Let them run `negative-best`.

## Prerequisites

- A running total over a list, also called a prefix sum.
- A hash map from a key to a number. It is the table here.
- Keeping a minimum during one pass.
