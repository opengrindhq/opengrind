## Pattern

One pass over the list with two running totals, and an inner loop that takes each number apart digit by digit.

## Key insight

Dividing by 10 splits a number into its last digit, the remainder, and everything before it, the quotient. Repeat until nothing is left, and every digit is taken once.

## Questions that lead there

1. Show `question`. What is the element total of this list, and what is the digit total?
2. Which of the two totals is a plain sum, and what makes the other one harder?
3. How would the digits come apart if you wrote the number as text? Show `as-text`, then step through it.
4. What should 11 add to the digit total? Show `repeats-dropped`, then step through it.
5. Without text, what do you get when you divide 18 by 10? What does the remainder tell you, and what is left?
6. What do you do with what is left, and when do you stop? Show `last-digit-first`, then step through it.
7. The digits come out from right to left. Does that matter here?
8. What happens at the 0 in 104? Is the number done?
9. Which numbers pull the two totals apart, and which don't? Show `two-totals`, then step through it.
10. What does the second way save, and does the time change?

## Traps

- **Adding a repeated digit once.** Ask: "What does 11 add to each total?" Let them run `double-count-trap`.
- **Leaving out numbers with one digit.** Ask: "What does 5 add to each total?" Let them run `single-one-digit`.
- **Stopping at a 0.** Ask: "The remainder is 0, but is anything left?" Let them run `ends-in-zeros`.
- **Cutting the number before adding it to the element total.** Ask: "What does the number hold after the inner loop?" Let them run `example-1`.

## Prerequisites

- Division with a remainder.
- Keeping a running total in a loop.
