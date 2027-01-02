## Pattern

Bitmask dynamic programming: one count for each set of primes already used.

## Key insight

A product is square-free when no prime is in it twice. So all that matters about the values picked so far is which primes they use, and there are only ten primes up to 30.

## Questions that lead there

1. Show `question`. 2 and 6 are each square-free. Is 2 × 6?
2. What has to happen in a product for a square to divide it?
3. How would you count the subsets with no cleverness at all? Show `every-subset`, then step through it.
4. Why can a branch stop at a crossed-out circle?
5. How many subsets could a list of 1,000 values have?
6. You have picked some values and want to add 6. What do you need to know about them?
7. Which primes can divide a value up to 30? How many sets of them are there?
8. The list `[6, 2, 1, 4, 3, 2]` has two 2s. How many of them can one subset hold, and how many ways are there to pick it?
9. Show `prime-sets`, then step through it. Before each step, ask which sets the next value may join.
10. What does a 1 change? Show `ones-and-empty`, then step through it.
11. Which subset was counted that shouldn't be?

## Traps

- **Skipping the 1s.** They have no primes, but they make new subsets. Let them run `ones-pair`.
- **Counting equal values once.** Two subsets with different positions are different. Let them run `twos`.
- **Picking two copies of a value.** Both bring the same prime. Ask what 2 × 2 is, then let them run `twos`.
- **Letting 4 through as "uses the prime 2".** Its own prime is already there twice. Let them run `squares-only`.
- **Keeping the empty subset.** Let them run `single-square`, where nothing can be picked.

## Prerequisites

- Splitting a small number into primes.
- Counting choices by adding and multiplying.
- Bits of an integer, with `&` and `|`.
