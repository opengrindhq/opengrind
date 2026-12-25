## Pattern

A running total over the list, where the answer is the distance between its highest and lowest points.

## Key insight

A run's sum is the running total after its last number minus the total just before its first. So the largest absolute sum is the highest total minus the lowest, with the starting zero counted.

## Questions that lead there

1. Show `question`. Can a run with a sum below zero be the answer?
2. How would you find the best run with no cleverness at all? Show `every-run`, then step through it.
3. How many runs is that for 100,000 numbers? Which numbers did each row add again?
4. What if you add the numbers only once, and note the total after each? Show `as-gaps` at its start.
5. Look at one run on that line. Where is the line just before it, and just after it? What does the difference tell you? Step through `as-gaps`.
6. So which two points of the line give the answer?
7. Does it matter which of the two comes first?
8. What do you need to remember while you walk the list once? Show `walk`, then step through it.
9. What is the total before the first number, and does it count? Show `no-zero`, then step through it.

## Traps

- **Chasing only the biggest positive sum.** Ask: "What if every number is negative?" Let them run `all-negative-trap`.
- **Leaving out the starting zero.** Ask: "What is the total before the first number?" Let them run `prefix-zero-trap`.
- **Measuring each total only from zero.** That tries only the runs that begin at the first number. Ask: "Could a run start later and do better?" Let them run `best-inside`.

## Prerequisites

- Loops over an array and keeping a running total.
- Absolute value, as the distance from zero.
