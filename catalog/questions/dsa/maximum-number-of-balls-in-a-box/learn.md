## Pattern

Counting: work out which group each item belongs to, and keep one count for each group.

## Key insight

A ball's digits have only one sum, so one digit sum settles its box for good. Keep a count for every box, and one pass over the balls is enough.

## Questions that lead there

1. Show `question`. Which box does ball 11 go into? Which other ball is in that box?
2. How would you get the digits of a number, one at a time? Show `digit-sum`, then step through it.
3. In that picture, one digit is 0. Why can't you stop there?
4. How would you count the balls in box 2 only?
5. How would you use that to find the fullest box? Show `one-box`, then step through it.
6. How many times did we add up the digits of ball 12? Did the sum ever change?
7. Once you know that ball 12 goes into box 3, what do you know about every other box?
8. So what could you keep, so that you never read an earlier ball again? Show `tally`, then step through it.
9. When ball 11 arrives, how do we know that box 2 already has a ball?
10. How many counts do you need when the largest ball is 100,000? Which ball has the largest digit sum?

## Traps

- **Leaving out the top ball.** Ask: "Does your loop ever reach the high limit?" Let them run `top-ball-counts`.
- **Too few counts.** Ask: "What is the largest digit sum of any ball up to 100,000?" An array of 45 counts ends at index 44. Let them run `top-of-range-alone`.
- **Adding the digits again until one digit is left.** Ask: "Ball 199 has digit sum 19. Is that a box number already?" Let them run `three-digit-run`.
- **Returning the box number.** Ask: "Does the question want which box, or how many balls are in it?" Let them run `top-ball-counts`.

## Prerequisites

- Loops over a range of integers, with both ends included.
- Remainder and whole-number division by 10.
- Reading and updating an array by index.
