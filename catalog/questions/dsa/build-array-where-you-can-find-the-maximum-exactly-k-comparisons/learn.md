## Pattern

Counting with dynamic programming: group the arrays by the two numbers that decide what can happen next, and count each group.

## Key insight

Only the raise count and the best so far affect the next value. So count the arrays in each pair of those numbers, not the arrays themselves. A new value keeps best v in v ways, or it is v and beats a smaller best from the row with one raise fewer. A running total adds up those smaller bests.

## Questions that lead there

1. Show `question`. Why does the first value always raise the best? What does a tie do?
2. How would you count these arrays with no cleverness at all? Show `every-array`, then step through it.
3. How many arrays is that for 50 positions and 100 values?
4. Look at the two orange boxes. Could any later value treat those two arrays differently? So what is worth remembering about an array?
5. Show `counts` at its start. What does one box mean, and why does one box already say 1?
6. An array has best 3. How many next values leave its best at 3?
7. How else can an array end with best 3? What was its best before, and how many raises did it have?
8. Step through `counts`. Before each step, ask which two rows of the before grid will be read.
9. Look at the orange strip. How do you get the sum for best 3 from the sum for best 2?
10. Which boxes hold the answer, and why is no array in two of them?

## Traps

- **Counting a tie as a raise.** Ask what happens to the best in the array 1, 1. Let them run `pair-of-ones`.
- **Giving a kept best only one choice.** Ask which values can follow a best of 2 without beating it. Let them run `example-1`.
- **Not counting the first value as a raise.** Ask what the best is before the array starts. Let them run `example-3`.
- **Filling the same grid from few raises to many.** The row above already holds the new value, so one array gets two values at once. Let them run `example-2`.
- **Multiplying in 32 bits.** Ask how large v times a count can get just before the remainder. Let them run `top-limits-middle` in C++ or Java.

## Prerequisites

- Grids stored as lists of lists, and nested loops.
- Taking a remainder to keep a large count small.
- Counting choices: when to multiply and when to add.
