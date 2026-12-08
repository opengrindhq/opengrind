## Pattern

Repeat a subtraction rule, but when a run of identical subtractions appears, count the whole run at once.

## Key insight

A run of subtractions of the same number is a division, and what is left over is the only thing that carries forward. So each round can be done with one division and one remainder, and the numbers shrink quickly.

## Questions that lead there

1. Work out the first few operations for 5 and 3. What repeats?
2. If one number is 10 times the other, how many operations happen before the bigger one drops below?
3. Does each operation count as one, or does a run of operations count as one?
4. After a run, what is left, and what does the next round need?
5. What is the smallest number of rounds you need before one value is 0?

## Traps

- **Counting a jump as one operation.** Ask: "How many times is 1 subtracted from 10 before 10 reaches 0?" Let them run `one-remainder-trap`.
- **Stopping at equal numbers.** Ask: "The statement says when to stop. Which number has to reach 0?" Let them run `equal-at-limit`.

## Prerequisites

- Integer division and the remainder.
- Loops that stop on a condition.
