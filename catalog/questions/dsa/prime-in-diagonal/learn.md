## Pattern

Filtering a set of candidates with a yes-or-no test. Collect the candidates the problem allows, test each one, and keep the best one that passes.

## Key insight

The diagonals hold only about 600 values for a 300 by 300 grid, and each value can be tested for primality in about 2,000 steps at most. A divisor larger than the square root always has a smaller partner, so the search can stop once it passes that root.

## Questions that lead there

1. How many cells lie on the two diagonals of a 300 by 300 grid? Do you need to read the rest?
2. What is a prime, and what is the quickest way to show a number is not prime?
3. If a number has a divisor, how small can the smaller partner of that divisor be?
4. For a value near 4 million, how far do you have to search before you can stop?
5. Once you have a prime, which values can you skip?

## Traps

- **Only the main diagonal.** Ask: "Does the other diagonal hold any numbers?" Let them run `anti-wins`.
- **Calling 1 prime.** Ask: "Is 1 prime? What should the answer be when there are no primes at all?" Let them run `one-is-not-prime`.
- **Stopping one step early.** Ask: "Is 25 prime? Which divisor shows it is not?" A search that stops before the root itself accepts squares of primes. Let them run `prime-squares`.

## Prerequisites

- Grids and their two diagonals.
- Remainders and divisibility.
- Why a divisor search only needs to go up to the square root.
