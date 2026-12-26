## Pattern

One-dimensional dynamic programming. Keep one box for each number, and fill them from the smallest up, so each new box reads boxes that are already filled.

## Key insight

A number's fewest moves is one more than the smallest count among the numbers its allowed moves reach. Every move leads to a smaller number, so going up from 1, those counts are already known.

## Questions that lead there

1. Show `question`. How many moves do 2, 3 and 4 each need?
2. From 10, which numbers can you reach in one move? Can you tell just by looking which is better?
3. If you can't tell, what do you have to try?
4. Show `every-move`, then step through it. How does each number get its count from the numbers under it?
5. How many times is 2 solved? Does its answer ever change?
6. What could you do with that answer the first time you find it?
7. Do moves ever lead to a bigger number? So in what order would you fill in the counts?
8. Show `boxes`, then step through it. Which boxes does each new box look at, and why are they already filled?
9. In the last step, which move does 10 take, and why isn't it the halving?
10. Show `halving-first`, then step through it. At which move does the rule go wrong?

## Traps

- **Halving whenever possible.** Ask: "After you halve 10, how many moves does 5 still need? And 9?" Let them run `halve-first-trap`.
- **Leaving out the divide by 3.** Ask which moves they used from 9. Let them run `no-thirds-trap`.
- **Dividing without checking the remainder.** Ask what their code does when it halves 5. Let them run `typical-five`.

## Prerequisites

- Recursion, and why it can repeat work.
- Filling an array from left to right.
- Remainders, to test whether a number divides evenly.
