## Pattern

Repeated subtraction is a remainder. Follow a rule by hand until its values repeat, then jump straight to the values that repeat.

## Key insight

While A is at least B, each operation takes one B off, down to the remainder. From there the operation only swaps two values that add up to B: the remainder and B minus the remainder. The answer is the smaller one.

## Questions that lead there

1. Show `question`. What does one operation give for 11 and 4? Which cells of the rows is that?
2. What does the next operation give? Does B ever change?
3. Show `walk`, then step through it up to the value 3. What will the operation do now that A is the shorter row?
4. Step on to the end. Why can we stop when A comes back to 3?
5. What if B is negative? Try 5 and -3 by hand, then show `negative-b`. Where is the smallest value?
6. And if B is 0?
7. How many operations does the walk need for A at a billion and B at 1?
8. Which values on the way down could be the answer? Can we skip the rest?
9. Show `two-values`, then step through it. What is left after every whole B is taken off?
10. What does the operation do to that number, and then to the result? Why do the two add up to B?
11. So what do we return?

## Traps

- **Returning the remainder alone.** Ask: "A is below B now. What does one more operation give?" Let them run `just-below-b`: the remainder of 9 by 10 is 9, but the answer is 1.
- **Returning the greatest common divisor.** Ask: "Which values can you reach from 3 when B is 10?" Let them run `a-below-b`: the greatest common divisor is 1, but the answer is 3.
- **No check for a negative B.** Ask: "On a number line, how far is 7 from -2?" Let them run `negative-b`: the answer is the starting 7, and the remainder formula gives a number below zero.
- **Dividing by zero.** Ask what the operation does when B is 0. Let them run `b-zero`.
- **Doing every operation.** Ask how many there are when B is 1. Let them run `b-is-one`.

## Prerequisites

- Absolute value as a distance between two numbers.
- Division with a remainder.
