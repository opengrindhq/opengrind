## Pattern

Precompute an answer for every value once, then answer each range query with a subtraction.

## Key insight

Whether a number qualifies never depends on the query. Decide that once for every number up to 8000, keep a running total, and the count for any range is the total at its right end minus the total just before its left end.

## Questions that lead there

1. For one query, how would you check a single number? What are its two checks?
2. If you repeat that for every number in every query, how much work is that?
3. Does the answer for a number change from one query to the next?
4. So what could you compute once, before reading any queries?
5. With a running total, how do you get the count between two values?
6. Which total must you subtract so the left end still counts?

## Traps

- **Digit one.** Ask: is 1 a prime number, and should it be a prime digit? Let them run `one-digit-trap`.
- **Only the first digit.** Ask what the last digit of 29 is. Let them run `first-digit-trap`.
- **Dropping the left end.** Ask whether a range from 23 to 23 contains 23. Let them run `left-end-trap`.

## Prerequisites

- Prime numbers and how to test one.
- Running totals over an array, and why a range is a difference of two of them.
