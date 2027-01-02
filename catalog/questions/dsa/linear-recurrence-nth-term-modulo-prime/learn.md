## Pattern

A rule that makes each term from the last few, asked for very far along. Write one step as a small table, double it, and join the jumps you need. This is matrix exponentiation.

## Key insight

Every step does the same thing to the last two terms. So two steps make one rule of the same form, and a jump can double in length on every pass. About 30 doublings cover a billion steps.

## Questions that lead there

1. Show `question`. How do you get 13, and what would the next term be?
2. How would you reach position 6 with no cleverness at all? Show `walk`, then step through it.
3. How many terms do you need to keep?
4. How many steps is that when `n` is a billion?
5. What changes from one step to the next, and what stays the same?
6. Show `two-steps` at its first stage. What does each row of the table say? Why is the bottom row 1 and 0?
7. Do the step twice in a row. How much of the newer term ends up in the new one? Show the second stage, then the check.
8. If two steps make one jump, what do two of those jumps make?
9. We stand at F(1) and want F(6). How many steps away is it, and which jumps add up to that?
10. Show `doubling`, then step through it. When is a jump taken, and when is it only doubled?
11. Which two numbers do you use the last green table on?

## Traps

- **Joining n steps instead of n − 1.** Ask where we stand before any jump. Let them run `example-1`: it gives 41, not 13.
- **Stopping the step-by-step loop one term early.** Ask which position the last pass fills. Let them run `example-3`: it gives 1, not 5.
- **Doubling the jump before taking it.** Ask how long the jump in hand is on the first pass. Let them run `example-3`: it gives 13, not 5.
- **Taking the remainder only at the end.** Ask how long the numbers in the table get. In C++ or Java, let them run `fifty`. In Python, let them run `max-n`.
- **A sum in 32 bits.** Ask how large twice one term plus three times another can be. Let them run `wrap-trap`.
- **Walking to n.** The answer is right, but it takes too long. Let them run `max-n`.

## Prerequisites

- A loop that carries two values from one pass to the next.
- Remainders: taking one after each addition or multiplication doesn't change the final remainder.
- Writing a number as a sum of 1, 2, 4, 8 and so on.
