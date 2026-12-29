## Pattern

Sort and scan for the smallest value that works, after replacing a list of divisibility checks with one check against the greatest common divisor (GCD).

## Key insight

A value divides every number in a list exactly when it divides their GCD. So one number stands for the whole list, and the answer is how many values come before the first one that divides it.

## Questions that lead there

1. Show `question`. After some deletions, which of the values left decides whether we succeed?
2. If you want to keep 5 as the smallest value, which values must go? Does 7 have to go too?
3. So in what order would you try the values? How do you know how many are deleted when you stop?
4. How would you check one value with no cleverness at all? Show `every-check`, then step through it. Why isn't 4 good enough?
5. How many checks could that take with 100,000 values and 100,000 numbers?
6. Name a number that divides both 24 and 36. Does it divide the gap between them too?
7. Which single number could stand for 24 and 36 together? Show `shared`, step through it, and ask before each step what will turn red.
8. What does the scan look like now? Show `one-check`, then step through it.
9. What if you reach the end and nothing passed? Show `none-fits`.

## Traps

- **Checking against one number of the list.** Ask: "Your value divides the first number. What about the others?" Let them run `first-number-trap`. Someone who checks only the last number should run `last-number-trap`.
- **Using the smallest number in the list as the stand-in.** 2 divides 4, the smaller of 4 and 9, but not 9. `first-number-trap` catches this too.
- **Scanning the values in the order given.** The values passed must be the smaller ones. Let them run `example-4`, where 6 comes first and an unsorted scan returns 0.
- **Counting equal values once.** One copy left behind is still the smallest. Let them run `repeated-values`.
- **Dividing the wrong way round.** The value must divide the GCD, not the other way. Let them run `even-pair`: 2 divides 6, but 2 is not a multiple of 6.
- **No answer for the end of the scan.** When no value divides the GCD, return -1. Let them run `gcd-is-one`.

## Prerequisites

- Remainders, and what it means for one number to divide another.
- The greatest common divisor of two numbers, and how to compute it by repeated remainders.
- Sorting a list and scanning it once.
