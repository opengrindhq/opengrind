## Pattern

Count the special numbers instead of the rest, then subtract. The special numbers have a shape you can list.

## Key insight

A number has exactly two proper divisors only when it has exactly three divisors in all. That happens only for the square of a prime. So the special numbers are few, and they can be found from the primes up to the square root of the range's top.

## Questions that lead there

1. Does a number count as its own proper divisor?
2. List the divisors of 4, 6, 8 and 9. Which ones have exactly two proper divisors?
3. Divisors pair up around the square root. What does that say about the count of divisors of a perfect square?
4. What are the divisors of `p` times `q` for two different primes? How many are there?
5. How large can the square root of the range's top be, and how many primes are below it?
6. How can you count the primes whose square falls in the range, without checking each number?

## Traps

- **Counting every square.** Ask whether 16 has exactly two proper divisors. Let them run `composite-squares`.
- **Leaving out the top.** Ask whether the top value of the range is included. Let them run `top-square`.

## Prerequisites

- Divisors and factor pairs.
- Integer square roots.
- Sieving primes up to a limit.
