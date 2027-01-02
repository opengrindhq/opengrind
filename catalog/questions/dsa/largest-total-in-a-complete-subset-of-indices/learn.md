## Pattern

Give each item a key that says which set it belongs to, then keep one total for each key. Here the key is a position's squarefree part, found with a sieve over the squares.

## Key insight

Divide each position by the largest square that goes into it. Two positions multiply to a square exactly when what is left over is the same.

## Questions that lead there

1. Show `question`. Which pairs of positions multiply to a perfect square?
2. How would you find every partner of one position with no cleverness? Show `every-row`, then step through it.
3. If 1 is a partner of both 4 and 9, must 4 and 9 be partners of each other? Why?
4. Which rows are green in the same columns? What did the second of them cost us?
5. Positions 2 and 8 are partners. Write 8 as a square times something. What do they share?
6. Divide the largest square out of every position. Show `leftovers`, then step through it.
7. Two positions leave the same number. Why is their product a square?
8. Two positions leave 2 and 6. Which prime in the product has no pair?
9. So how many totals do we need, and how many does each position touch? Show `one-total`, then step through it.
10. Why do we take the whole row and never part of it?

## Traps

- **Dividing out only 4.** Ask: "Is 9 a square too?" Let them run `odd-square-trap`.
- **Taking only the positions that are squares themselves.** Ask whether 2 and 8 are partners. Let them run `pair-beats-single`.
- **Returning the largest single value.** Let them run `pair-beats-single`, where two values of 10 beat 15.
- **Counting positions from 0.** Ask what position `nums[0]` has. Let them run `example-1`.
- **A 32-bit total.** Ask how large a hundred values of 10⁹ get. Let them run `large-top-values`.

## Prerequisites

- Writing a number as a product of primes.
- A perfect square holds every prime an even number of times.
- Keeping a total for each key in a hash map or an array.
