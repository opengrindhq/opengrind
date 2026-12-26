## Pattern

The Sieve of Eratosthenes: let each prime cross out its multiples in a range, rather than testing each number on its own. The primes come out in order, so the nth one is a place in a list.

## Key insight

A number that is still standing when the walk reaches it is prime. Every number that isn't prime has a prime factor no larger than its square root, and that prime has already crossed it out. The range must reach the nth prime, and that is further than ten times n when n is large.

## Questions that lead there

1. Show `question`. Which prime stands at place 4? Is 1 in the list?
2. How would you test one number, with no cleverness at all? Which is the last divisor you need to try, and why?
3. Show `one-by-one`, then step through it. How often is 2 tried?
4. For the largest n the walk goes past 100,000. Which work is repeated on the way?
5. Once you know that 2 is prime, what do you know about every later even number? Did that take any division?
6. Show `cross-out` and step to 3. What does 3 still standing tell you about 3?
7. Before 3 crosses anything out, which of its later multiples is the first still standing? Why is 6 already gone?
8. Why does 7 cross out nothing here? What does that say about the numbers left?
9. We chose the end of the range before we knew the answer. How far must it go? Show `range` and step through it.

## Traps

- **Counting 1 as a prime.** Ask whether 1 is greater than 1, as a prime must be. Let them run `first-prime`.
- **Forgetting that 2 is prime.** If you walk only odd numbers, what is the second prime? Let them run `second-prime`.
- **A range that stops at ten times n.** Ask whether the 10,000th prime is below 100,000. Let them run `top-prime`.
- **Reading the wrong place in the list.** The list counts from 0, so the nth prime is at `n - 1`. Let them run `third-prime`.

## Prerequisites

- What a prime, a divisor and a multiple are.
- Loops over a range, and an array of flags, one for each number.
- Square roots, to know which divisors are worth trying.
