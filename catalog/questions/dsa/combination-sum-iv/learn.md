## Pattern

Count the ways to build each smaller total once, then add them up for every larger one. This is dynamic programming over totals.

## Key insight

Every sequence has exactly one first number. After it, the rest can be any sequence that makes what is left. So the count for a total is the counts for what each first number leaves, added up.

## Questions that lead there

1. Show `question`. Is 3 + 5 the same sequence as 5 + 3 here?
2. If you pick the first number of a sequence, what question is left?
3. Show `first-number` and step through it. What does one green circle stand for? How do you read its sequence off the lines?
4. At its last step, what do the orange circles have in common? Could their answers ever differ?
5. So how many different totals are there to work out, and how many numbers do you try for each?
6. How many sequences make a total of 0, and why is it not zero of them?
7. Show `boxes` and step through it. Before each step, ask which boxes the next one reads, and what it will say. Why are those boxes already final?
8. In box 8, why is no sequence missed, and none counted twice?
9. Show `loops-swapped` and step through it. Which sequence is missing at the end, and why could the code never build it?

## Traps

- **Loops the wrong way round.** Numbers outside and totals inside counts each set of numbers once, whatever its order. Let them run `order-counts`.
- **Using each number once.** Ask whether a number can come up twice in a sequence. Let them run `repeat-needed`.
- **The empty start.** Ask what box 0 should say. With 0 there, every box stays 0. Let them run `one-coin`.
- **Not checking that the number fits.** `total - x` goes below zero. Let them run `nothing-fits`.
- **Expecting every box to be small.** Only the answer is promised to fit in 32 bits. With even numbers and an odd target, the answer is 0, yet the even boxes can grow huge. In C++, use an unsigned type, so the overflow is harmless.

## Prerequisites

- Recursion, and what one call returns.
- Filling a list from left to right using earlier entries.
