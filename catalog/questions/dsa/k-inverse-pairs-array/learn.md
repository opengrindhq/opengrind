## Pattern

Counting with dynamic programming: add one number at a time, and keep how many arrangements have each number of inverse pairs.

## Key insight

The largest number makes one inverse pair with each number after it, so it adds between 0 and size minus 1, each in exactly one way. Each count is then a window of the row before. Running totals of that row give any window with one subtraction.

## Questions that lead there

1. Show `question`. Which pairs do the arrows join, and why those?
2. How would you count with no cleverness at all? Show `every-order`, then step through it.
3. How many arrangements would that check for 1000 numbers?
4. Take an arrangement of three numbers. Where can you put the 4? Show `where-it-goes` up to the three numbers.
5. How many new pairs does each place make? Do the old pairs change? Now show the other groups.
6. You want 3 pairs in the end. How many could the arrangement have had before the 4 went in?
7. So which counts from the row above go into one new count? Show `sums`, then step through it.
8. What do the orange boxes mean? What is the most pairs one number can add?
9. Why is no arrangement counted twice?
10. Move one box to the right. Which blue boxes change?
11. How could you get that sum without adding the boxes one by one? Show `window`, then step through it.

## Traps

- **Reaching too far back.** Ask: "How many pairs can the 2 make at most?" Let them run `two-numbers-two-pairs`.
- **Counting at most k.** Ask whether the question wants exactly k. Let them run `three-numbers-one-pair`.
- **Leaving out the modulus.** Ask: "How big does the count get for 1000 numbers?" Let them run `max-corner`.
- **Trying every arrangement.** Ask how many orders 12 numbers have. Let them run `twelve-numbers-thirty-pairs`.
- **Going negative after the subtraction.** Outside Python, this can happen when the running totals are reduced too. Ask which of the two totals is larger then. Let them run `twenty-numbers-hundred-pairs`.

## Prerequisites

- Counting arrangements, and building a count from a smaller one.
- Prefix sums over an array.
- Taking a remainder after adding and subtracting.
