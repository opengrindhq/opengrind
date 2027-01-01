## Pattern

Set intersection: start with every candidate, and let each number drop the ones it lacks.

## Key insight

A digit that one number lacks can never be the answer. So each number only shrinks the candidates, and what is left after all three is in every number.

## Questions that lead there

1. Show `question`. Which digit is in all three, and how did you find it?
2. Does it have to sit in the same place in each number? Show `same-place`, then step through it.
3. Which digits could possibly be the answer, if it must be in the first number?
4. How would you check one of them against the other two? Show `look-up`, then step through it.
5. With much longer numbers, what work would that repeat?
6. Before you read any number, which digits could be the answer?
7. You read one number. Which digits can you rule out for good?
8. What is left after the third number? Show `keep-shared`, then step through it.
9. What if nothing is left? Show `none-left`.

## Traps

- **Comparing place by place.** Ask: "Could the digit be first in one number and last in another?" Let them run `same-position-trap`.
- **Stopping at two numbers.** A digit in the first two numbers may be missing from the third. Let them run `two-of-three`.
- **Counting copies.** Waiting for a total count of exactly 3 fails when a number repeats the digit. Let them run `repeated-digit`.
- **Treating 0 as "nothing found".** Ask what the code returns when the shared digit is 0. Let them run `zero-shared`.

## Prerequisites

- Getting the digits of a number, through its text or with division and remainder.
- Sets: adding a value, and asking whether a value is in one.
