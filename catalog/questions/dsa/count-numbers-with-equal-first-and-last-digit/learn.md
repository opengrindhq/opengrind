## Pattern

Count up to a limit, by length and first digit, then subtract two such counts to get a range.

## Key insight

The first digit fixes the last one, so only the middle digits are open. Those can be counted in groups, without visiting any number.

## Questions that lead there

1. Show `question`. Which of these numbers count, and why?
2. How would you count them with no cleverness at all? Show `every-number`, then step through it.
3. How many checks is that when the range runs from 1 to 10^15?
4. Suppose you could count from 1 up to any limit. How would you get the count from `low` to `high`?
5. How many one-digit numbers count? And which two-digit numbers start with 2 and end with 2? Show `by-length`, then step through it.
6. Which cells cancel, and what are the two that are left?
7. Take three-digit numbers that start with 3. What is the last digit? How many choices does the middle have?
8. Now the limit is 3523. What about starts 1 and 2, and starts 4 to 9?
9. For start 3, which second digits are safe, whatever comes next? Show `one-start` and go through its groups.
10. When both middle digits equal the limit's, what still has to be checked?

## Traps

- **Taking away the count up to low.** That removes low itself. Let them run `single-eleven`.
- **Forgetting the limit itself.** When the walk can follow the limit to its end, the limit is one more number. Let them run `example-4`, where 3523 is lost.
- **Not checking the last digit against the limit.** Up to 10, the number 11 must not be counted. Let them run `single-ten`.
- **Leaving out one-digit numbers.** Their first and last digit are the same digit. Let them run `example-3`.

## Prerequisites

- Reading the digits of a number from its text.
- Counting choices by multiplying them.
