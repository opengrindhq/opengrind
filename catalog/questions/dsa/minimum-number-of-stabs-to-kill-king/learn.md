## Pattern

One-dimensional dynamic programming. Keep one box for each health, and fill them from the lowest up, so each new box reads boxes that are already filled.

## Key insight

A health's fewest stabs is one more than the smallest count among the healths its stabs reach. Every stab lands on a lower health, so going up from 1, those counts are already known.

## Questions that lead there

1. Show `question`. Which healths can one stab reach from 12? Why isn't 3 one of them?
2. How many stabs do 1, 2, 3 and 4 each need?
3. Can you tell just by looking which stab from 12 is best? If not, what do you have to try?
4. Show `every-stab`, then step through it. How does each health get its count from the healths under it?
5. What do the orange healths have in common? Does a health's answer ever change?
6. What could you do with an answer the first time you find it?
7. Does a stab ever raise the health? So in what order would you fill in the counts?
8. Show `boxes`, then step through it. Which boxes does each new box look at, and why are they already filled?
9. How far do you need to try the smaller factor before you have seen every pair?
10. Show `first-factor`, then step through it. At which stab does the rule lose, and how do the boxes show it?
11. Show `lowest-landing`, then step through it. Why does taking just 1 away win here?

## Traps

- **Stopping at the first factor found.** Ask: "From 30, how many stabs does 15 still need? And 6?" Let them run `trap-30`.
- **Always dropping as low as possible,** or trying to take 1 away only when there is no factor pair. Ask what 32 can do that 11 can't. Let them run `trap-33`.
- **Missing equal factors.** The loop must still run when the smaller factor times itself equals the health. Let them run `four`.
- **Landing on the smaller factor.** Ask which factor the king keeps. Let them run `eight`.
- **Stopping at a health of 1.** It still needs one stab. Let them run `example-3`.

## Prerequisites

- Recursion, and why it can repeat work.
- Filling an array from left to right.
- Finding the factor pairs of a number by trying divisors up to its square root.
