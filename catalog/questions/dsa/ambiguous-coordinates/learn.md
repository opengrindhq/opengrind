## Pattern

Try every choice, in two independent halves: split the string, list the ways to read each side, then pair them up.

## Key insight

Once the comma is placed, the two sides don't affect each other. Each side has only a few ways to be read, and its front and its end decide which are allowed.

## Questions that lead there

1. Show `question`. What was deleted from the string, and what is still there?
2. How many places can the comma go, if there are four digits?
3. Say the comma is placed. Does the way you read x change how you can read y?
4. Show `read-parts` at its start. Look at the row for `102`. Why does it have three boxes?
5. Step to the first red zero. Which rule does it break? Where could a point go to fix it?
6. Step through the row for `010`. What goes wrong with each of its three ways?
7. So what does a zero in front of a longer part tell you about the point? What does a zero at the end tell you?
8. Show `pair-up`. Two ways to read x and two ways to read y make how many pairs?
9. Show `every-split`, then step through it. Why does the last split add nothing?
10. Could the same pair ever come out twice?

## Traps

- **Keeping a zero at the end after the point.** Ask whether 10 can also be read as 1.0. Let them run `trailing-zero-trap`.
- **Keeping an extra zero in front.** Ask what 01 becomes with no point. Let them run `example-2`.
- **Banning every number that starts with zero.** Ask whether 0 and 0.05 are allowed. Let them run `leading-zero-one`.
- **Checking the value instead of the digits.** The part 00 has the value zero, but it is not written as 0. Let them run `example-3`.

## Prerequisites

- Slicing a string into two parts.
- Nested loops over two lists.
