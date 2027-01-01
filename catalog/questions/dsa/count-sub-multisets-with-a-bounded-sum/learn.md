## Pattern

A bounded knapsack that counts: a box for each sum, filled one distinct value at a time, with stride prefix sums.

## Key insight

For each value, only the number of copies matters. Taking 0 to `count` copies adds up boxes one value apart. A running total does that with one subtraction: allow any number of copies, then take off the picks with too many.

## Questions that lead there

1. Show `question`. Why is {3} counted once, when there are two 3s?
2. So what do we decide for each distinct value?
3. Could we list every pick? What about the values 1 to 199?
4. The sums stay small. What could we keep for each sum?
5. With no values at all, which sums can we make? Show `each-count` at the start.
6. Let in the 2. Which boxes above lead to the sum 2? Step through the first row.
7. Now the two 1s. How many boxes does each sum read? Step to the end.
8. What if there were 20,000 ones?
9. What do the boxes for two sums one value apart have in common? Show `one-subtraction`, then step through the first row.
10. The running total allows any number of copies. Which boxes are too many? Step until an orange box appears.
11. What do zeros do to a sum, and so to the count?

## Traps

- **Treating each copy as its own item.** Ask whether taking the first 2 differs from taking the second. Let them run `twin-trap`.
- **Forgetting the zeros.** Ask how many picks `[0, 0, 0]` has. Let them run `zero-only`.
- **Going back `count` values, not `count + 1`.** Ask which number of copies just went missing. Let them run `single-value`.
- **Keeping only the running total.** Ask how many copies it allows. Let them run `mixed-small`.

## Prerequisites

- Counting how often each value appears.
- Prefix sums: a range's total as the difference of two running totals.
- Filling a table of answers from smaller answers.
