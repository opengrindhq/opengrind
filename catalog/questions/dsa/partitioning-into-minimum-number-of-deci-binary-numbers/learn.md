## Pattern

Greedy: find the one digit that needs the most numbers, then show that every other digit fits into those same numbers.

## Key insight

A deci-binary number adds at most 1 to any place, so a digit `d` needs at least `d` numbers. Those numbers have room for every smaller digit too. So the largest digit is the answer.

## Questions that lead there

1. Show `question`. How many deci-binary numbers does a single digit 7 need? Why can't one number add 2 to a place?
2. If you take one deci-binary number away from `3052`, what is the most it can take from each digit?
3. What happens if you do that again and again? Show `peel`, then step through it.
4. Which digit was the last to run out? How many rounds did it take part in?
5. Could we stop when the first digit runs out? Show `stop-early`, then step through it.
6. Now look at one digit at a time. If we already have three numbers, does a 2 need a new one? Does a 5?
7. Show `scan`, then step through it. When does a green cell appear?
8. So what must the code remember as it reads the digits?
9. Could fewer numbers work, with a carry helping out? What would a place have to add up to for a carry?

## Traps

- **Stopping when the first digit runs out.** Ask: "Is a bigger digit further along?" Let them run `leading-small`.
- **Counting the places that hold the largest digit.** Ask: "Can one number put a 1 in both places?" Let them run `repeated-top`.
- **Adding up the digits.** Ask: "Does each place need numbers of its own?" Let them run `example-1`.

## Prerequisites

- Reading a number as a string of digits.
- Column addition, and when a carry happens.
