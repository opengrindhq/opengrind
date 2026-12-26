## Pattern

One pass with a running minimum: the best pair that ends at a number needs only one thing from everything before it.

## Key insight

Once you fix the second number, only the smallest number before it matters. Moving on, that smallest number either stays or becomes the number you just passed. So one variable carries everything forward.

## Questions that lead there

1. Show `question`. The largest number here is 9 and the smallest is 2. Why isn't the answer 7?
2. What's the slow but certain way? Show `all-pairs`, then step through it: each step fills one row of the grid. How many pairs is that for 1,000 numbers?
3. Suppose you already know the second number. Which earlier number do you pair it with? Show `fixed-second` up to the second number and those before it, and let them answer before the crosses.
4. So how much do you need to know about the earlier numbers?
5. When you move one index on, how can that one number change?
6. So what do you keep as you walk the list once? Show `one-pass`, then step through it. Why can the rows above be crossed out when the line drops?
7. The line drops at index 2, after a difference of 4 was found. What must happen to the best so far?
8. What if every number is smaller than the one before? Let them answer, then show `only-falls` and step through it.
9. What if the next number equals the smallest so far? Is that a pair?

## Traps

- **Subtracting the smallest number from the largest.** Ask: "Which of the two comes first?" Let them run `multiple-dips`.
- **Starting from the smallest number of all.** It can come after the best pair. Let them run `global-min-at-end`.
- **Starting the best at 0.** With no pair, the answer must be -1. Let them run `strictly-decreasing`.
- **Counting equal numbers as a pair.** The second must be larger, or a difference of 0 gets in. Let them run `two-equal`.
- **Resetting the best at a new low.** A better pair may already be found. Let them run `global-min-at-end`.

## Prerequisites

- Walking a list once while keeping a running value.
- Telling apart "the best so far" and "the best pair that ends here".
