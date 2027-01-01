## Pattern

Digit dynamic programming: build the numbers one digit at a time, and keep one count for each remainder instead of the numbers themselves.

## Key insight

Two prefixes that leave the same remainder behave the same from then on. Any digit written after both gives the same new remainder, so they can be counted together.

## Questions that lead there

1. Show `question`. Which digits can position 1 take, and why not 0? Which can position 2 take?
2. How would you get the answer with no cleverness at all? Show `every-number`, then step through its first rows.
3. Step to the row for first digit 8. Which earlier row does it repeat, and why?
4. How many numbers would ten positions give? What about 2000?
5. A number leaves `r`. You write digit `c` after it. What does the new number leave? Do you need the number itself?
6. So what is enough to remember after each position?
7. Before any digit is written, what should the counts be?
8. Show `by-remainder`, then step through it. At box 1, why does every blue box gain 2?
9. Which box is the answer once the last position is done?

## Traps

- **Letting the first digit be 0.** Ask which digits make a real one-digit number here. Let them run `leading-zero-trap`.
- **Treating position 1 as prime.** Ask for the smallest prime. Let them run `leading-zero-trap`: it gives 4, not 5.
- **Counting positions from 0.** Every prime position moves one place. Let them run `example-2`, where the answer is 0.
- **Adding into the row being read.** Ask what happens to a count that lands on a remainder not yet handled. Let them run `example-3`.
- **Adding 1 instead of the whole count.** Ask how many numbers a box stands for. Let them run `two-digits-all`.
- **Forgetting to multiply the remainder by 10.** Ask what writing a digit at the end does to the digits before it. Let them run `two-digits-mod7`.

## Prerequisites

- Remainders, and that they can be taken at every step of a sum.
- Finding the primes up to a limit.
- Filling one row of values from the row before.
