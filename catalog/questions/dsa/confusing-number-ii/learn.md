## Pattern

Digit DP: count the numbers up to a limit one place at a time, a whole block at once. Then correct the count with a short list of the numbers that turn into themselves.

## Key insight

Once a number has a smaller digit than `n` at some place, every later place is free. So the turnable numbers are counted in blocks. Among them, a number that turns into itself has its last digit forced by its first, so those are few enough to list.

## Questions that lead there

1. Show `question`. What does 16 turn into? What about 10, 12 and 69?
2. How would you count with no cleverness? Show `every-number`, then step through it. How many checks is that for a billion?
3. Which digits can a confusing number hold? What was wasted in that picture?
4. How could you reach only the numbers made of those digits? Show `build`, then step through it. Why is no number missed?
5. There are almost two million of those up to a billion. Do you need to see each one to count it?
6. Show `walk` at its start. Which of these numbers can you count without comparing them with 69?
7. Step through `walk`. At each place, how many turnable digits are smaller, and how many ways are there to fill the rest?
8. What should the walk do at the 2 of 1234?
9. Is that count the answer? Which of the counted numbers are not confusing?
10. If a number turns into itself and starts with 6, how must it end? What can stand in the middle? Show `wrap`, then step through it.
11. Show `take-away` and step through it. Which listed texts change nothing, and why?

## Traps

- **Treating zero as a digit that can't be turned.** Ask what 10 turns into. Let them run `one-thousand`.
- **Taking off only 1 and 8.** Ask what 11 and 69 turn into. Let them run `sixty-nine`.
- **Letting the first digit be zero.** The walk then counts numbers with fewer digits a second time. Let them run `sixty-nine`.
- **Going on past a digit that can't be turned.** No turnable number matches n any more. Let them run `twelve-thirty-four`.
- **Adding n itself when it can't be turned.** Let them run `seven-cannot-turn`.
- **Checking every number up to a billion.** Ask how long that would take. Let them run `billion`.

## Prerequisites

- Reading a number one digit at a time, from the left.
- Multiplying choices: two places with five digits each give 5 × 5 numbers.
