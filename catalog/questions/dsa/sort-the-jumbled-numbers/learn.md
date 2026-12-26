## Pattern

Sort by a key: work out one new value for each number, then sort the original numbers by it.

## Key insight

The new value of a number depends only on its own digits, so work it out once. Then one sort by new value gives the answer, as long as equal new values keep their input order.

## Questions that lead there

1. Show `question`. What does 12 become, and what is its new value?
2. What do we compare, and what do we return?
3. How would you build the output one number at a time? Show `insert-each`, then step through it.
4. When does a number stop moving left? What if the number before it has an equal new value?
5. How many comparisons could that be for 30,000 numbers? How often are the digits of one number replaced?
6. Does the new value of a number ever change? So how many times do you need to work it out?
7. What is left to do once every new value is written down? Show `one-sort`, then step through it.
8. Can two different numbers get the same new value? Which goes first? Show `tie-by-size`, then step through it.
9. Could you compare the replaced digits as text? Show `as-text`, then step through it.

## Traps

- **Comparing the new values as text.** Ask: "Is 10 before or after 9 as text? As numbers?" Let them run `string-trap`.
- **Putting the smaller number first on a tie.** Ask: "Which of the two came first in the input?" Let them run `tie-trap`.
- **Treating the number 0 as having no digits.** Ask: "What is the new value of 0 when digit 0 becomes 5?" Let them run `zero-mapped`.

## Prerequisites

- Sorting with a key.
- Splitting a number into its digits.
