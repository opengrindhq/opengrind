## Pattern

Bitmask dynamic programming: one least total for each set of broken locks.

## Key insight

Orders that broke the same locks have the same factor and the same locks left. So only the least total for each set matters.

## Questions that lead there

1. Show `question`. How many minutes does the lock of strength 5 take at factor 1? And at factor 2?
2. Would it always work to break the quickest lock first? Show `cheapest-first`, then step through it. Which of the last two locks gained by waiting?
3. How could you be sure of the least total, with no cleverness at all? Show `every-order`, then step through it.
4. How many orders are there for 8 locks? And for 12?
5. Look at the two orange boxes in the last step. Which locks has each path broken, and what is left to do?
6. So which of those two totals is worth keeping?
7. What would you store, then, and for which sets?
8. How do you know the sword's factor from the set alone?
9. How can one integer say which locks are broken?
10. In what order can you go through those integers, so that a total is final before you go on from it? Show `every-set`, then step through it.
11. Where is the answer at the end?

## Traps

- **Breaking the quickest lock each time.** Ask: "Does every lock gain the same by waiting?" Let them run `cheapest-first-trap`, where it gives 7, not 6. Sorting the strengths from weakest to strongest gives 7 there too.
- **Breaking the strongest lock first.** Ask: "Which factor does the strongest lock meet if it goes first?" Let them run `example-1`, where it gives 8.
- **Rounding the minutes down.** Ask: "After 2 minutes at factor 2, is a lock of strength 5 broken?" Let them run `example-1`, where it gives 4.
- **Carrying leftover energy to the next lock.** Ask: "What is the energy right after a break?" Let them run `example-2`, where it gives 9.
- **Taking the factor from the locks still unbroken.** Ask: "What is the factor before the first break?" Let them run `one-lock`, where it gives 2.
- **Tracking strengths instead of positions.** Ask: "If two locks have the same strength, how do you know both are broken?" Let them run `two-equal-locks`, where it gives 4.
- **Starting every box at 0.** Ask: "What should a box say before any total reaches it?" Let them run `example-1`, where it gives 0.

## Prerequisites

- Dividing integers and rounding up.
- Setting, testing and counting the bits of an integer.
- Filling a table from smaller cases to larger ones.
