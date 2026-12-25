## Pattern

The Sieve of Eratosthenes, then one walk over neighbours: let each prime strike out its multiples, then compare each prime with the one before it.

## Key insight

Two primes with a third between them are never the closest pair, because their gap is two smaller gaps added together. So once every prime is known, one walk that remembers the previous prime finds the answer.

## Questions that lead there

1. Show `question`. Which numbers in this range are prime? Which two are closest?
2. How would you test one number, with no cleverness at all? Which is the last divisor you need to try, and why?
3. Show `one-by-one`, then step through it. How often is 2 tried?
4. A prime near a million needs almost 1,000 divisions. What does that mean for a range of a million numbers?
5. Suppose you had the primes. Show `prime-between` one part at a time. Could the outer two ever be the closest pair?
6. Show `scan` and step through it. Which one earlier prime do we need to remember?
7. What should happen when a new gap equals the best one? Show `ties` one part at a time and ask which pair is right.
8. Back to finding the primes. Once you know that 2 is prime, what do you know about every later even number? Did that take a division?
9. Show `strike-out` and step until 2 has nothing left to strike. What does 3 still standing tell you about 3?
10. Why does 3 start at 9 and not at 6? When can we stop?

## Traps

- **Replacing the best on an equal gap.** Ask which pair the question wants when several share the smallest gap. Let them run `tie-first`.
- **Stopping one short of right.** Ask whether right itself can be one of the two primes. Let them run `right-end-prime`.
- **Counting 1 as a prime.** Ask what the pair would be if 1 were allowed. Let them run `from-one`.
- **No pair to return.** Ask what the code returns when the walk meets only one prime. Let them run `one-prime-range`.

## Prerequisites

- What a prime, a divisor and a multiple are.
- An array of flags, one for each number.
- Square roots, to know where to stop.
- Keeping the best value seen so far in one walk.
