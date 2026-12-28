## Pattern

Count the splits of every beginning of the string, grouped by how many digits the last number has.

## Key insight

With no leading zeros, a number with fewer digits is always smaller. So digits are compared only between neighbours of the same length, and one running total covers every shorter length.

## Questions that lead there

1. Show `question`. Why does the first list count and the second one not?
2. How many ways are there to cut four digits, if any cut is allowed? And for 3,500 digits?
3. Which is bigger, 9 or 10? Which comes first as text? Show `as-text`, then step through it.
4. When is it safe to compare two numbers digit by digit?
5. Fix the last number. What could the number before it be if it is shorter? If it is longer?
6. How many numbers of exactly the same length could stand right before it?
7. So what do you need to remember about each beginning of the string? Show `by-length` at its start.
8. Step through `by-length`. Before each step, ask which earlier cells it will read.
9. Stop where the last number is 10. Why does the blue cell count, and why is the other one red?
10. With thousands of lengths in a row, what does the right grid save?

## Traps

- **Comparing neighbours as text.** Ask: "Which is bigger as text, 9 or 10?" Let them run `nine-then-ten`.
- **Letting a number start with a zero.** Ask what the second number of 1 and 010 is. Let them run `example-2`.
- **Refusing equal neighbours.** The list must not go down, but it may stay level. Let them run `four-ones`.
- **Counting longer numbers before a shorter one.** Taking the earlier row's whole total every time lets them in. Let them run `counting-down`.
- **Reading past the end of an earlier row.** Ask what can come before a number that is longer than all the text before it. Let them run `example-1`.

## Prerequisites

- Cutting a string into pieces by start and end position.
- Building an answer for a longer beginning from answers for shorter ones.
- Keeping a count modulo a large number, including after a subtraction.
