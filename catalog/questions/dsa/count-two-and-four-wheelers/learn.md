## Pattern

Two totals and two unknown counts: solve two linear equations.

## Key insight

A four-wheeler is a two-wheeler with 2 more wheels. After giving every vehicle 2 wheels, each pair left over makes one four-wheeler.

## Questions that lead there

1. Show `question`. What do both kinds of vehicle have in common, and where do they differ?
2. Now say there are 7 vehicles and 20 wheels. If you knew the number of four-wheelers, could you say the number of two-wheelers?
3. How would you find that number with no cleverness at all?
4. Show `every-split`, then step through it. By how much does the count change each time, and why?
5. How many tries could that take with 100,000 vehicles?
6. The count starts at 14 and has to reach 20. Can you say how many steps that is, without taking them?
7. Show `hand-out`, one stage at a time. After every vehicle has 2 wheels, where can the others be?
8. How would you write that as three lines of code?
9. Could a count ever come out below zero, or not whole? Which limits in the question stop that?
10. Show `one-each`, one stage at a time. What went wrong, and how would you catch it by checking your answer?

## Traps

- **Forgetting to halve.** Ask: "How many of the extra wheels does one four-wheeler take?" Show the picture of the wrong idea, then let them run `wheels-not-halved`.
- **Dividing all the wheels by 4 first.** That uses up the wheels but leaves too few vehicles. Ask them to add up the two counts. Let them run `mixed-eight`.
- **Returning the counts the wrong way round.** Two-wheelers come first. Let them run `hundred-mostly-two`.
- **Stopping the loop one try early.** Then the split with only four-wheelers is never tried. Let them run `seven-four-wheelers`.

## Prerequisites

- Whole-number division.
- Writing a total as a sum of unknown counts.
