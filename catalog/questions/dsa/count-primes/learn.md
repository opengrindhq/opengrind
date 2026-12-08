## Pattern

Counting a set of numbers with a property, where it is faster to mark the numbers that fail than to test each one.

## Key insight

Each composite number has a smallest prime factor, and that prime crosses it out. A prime p only needs to cross out multiples from p times p onward, because smaller multiples were already crossed out by smaller primes. So the work over all primes stays close to n.

## Questions that lead there

1. How many divisions does it take to test one number of size n on its own?
2. If you know 2 is prime, what can you say about every even number?
3. Which multiples of 3 are still unmarked once 2 has done its work?
4. Why can crossing out start at the square of the prime rather than at the prime itself?
5. Which numbers are left unmarked at the end, and which ones does the question ask for?

## Traps

- **Counting n itself.** Ask whether the question includes n when n is prime. Let them run `seven-is-prime`.
- **Stopping the walk one short of the root.** Ask whether a prime whose square is just below n still gets its multiples crossed out. Let them run `prime-square-below`.
- **Small n.** Ask what the answer is when n is 2, so no prime is below it. Let them run `two-is-prime`.
- **Testing each number alone.** Ask how many checks the largest input needs. Let them run `limit-max`.

## Prerequisites

- Divisibility and what a prime is.
- Arrays of flags, and marking them.
- Square roots, to know when to stop checking divisors.
