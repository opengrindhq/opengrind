## Pattern

Turn an equation with two unknowns into a product, then count the ways a fixed number splits into two factors.

## Key insight

Clear the fractions, then shift each variable by n. The shifted variables multiply to a fixed value, n squared. Every positive divisor of that value gives one pair, so the answer is the number of divisors of n squared.

## Questions that lead there

1. Clear the fractions. What equation do you get?
2. Shift x and y by n. Is there a product that stays fixed?
3. How many ways can a fixed number be split into two positive factors?
4. How can you count divisors without listing them all?

## Traps

- **Counting the divisors of n.** Ask which number's prime exponents are doubled here. Let them run `two-trap`.
- **Stopping the loop too soon.** Ask what happens when the square of the next prime equals what is left of n. Let them run `nine`.
- **Dropping the last prime.** Ask what is left of n when the loop stops, and whether it still counts. Let them run `seven-trap`.

## Prerequisites

- Prime factorization by trial division up to the square root.
- Counting divisors from prime exponents.
- Rearranging a reciprocal equation by clearing fractions.
