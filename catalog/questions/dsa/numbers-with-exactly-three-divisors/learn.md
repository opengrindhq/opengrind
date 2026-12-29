## Pattern

Work out what an answer must look like, then make the answers directly. Here each one is a prime times itself, and the Sieve of Eratosthenes finds the primes up to the square root of `n`.

## Key insight

Divisors come in pairs that multiply to the number. A count of three needs one divisor that is its own partner, so the number is `p × p`. Nothing else may divide `p`, so `p` is prime.

## Questions that lead there

1. Show `question`. How many divisors does 4 have, and how many does 6 have?
2. How would you find these numbers with no cleverness at all? Show `every-number`, then step through it.
3. What do you notice about the middle divisor of 4 and of 9?
4. How many divisions would that take for a billion?
5. If 2 divides 12, which other divisor do you know at once? Show `partners`, the first row only.
6. If divisors come in pairs, how can there be three? Show the second row.
7. 16 is 4 times 4. Why does it have more than three? Show the third row.
8. So what must be true of `p`? And how large can `p` be when `n` is 120?
9. Which numbers up to 10 can't be prime once you know 2 is? Show `walk`, then step through it. Before 4, 6 and 9, ask whether we keep the square.
10. Why does 5 have nothing left to strike out?
11. What should happen when `n` is exactly 49? Show `one-short`, then step through it.

## Traps

- **Stopping one short of the root.** Ask: "When n is 49, does 7 get its turn?" Let them run `prime-square-limit`.
- **Squaring every number.** The first example still passes, so it looks right. Ask how many divisors 16 has, then let them run `example-2`.
- **Starting at 1.** Ask which numbers divide 1. Let them run `example-3`.
- **Keeping a number as soon as its count reaches three.** Ask how many divisors 6 has in the end. Let them run `example-1`.

## Prerequisites

- Loops and the remainder operator.
- What a prime, a multiple and a square root are.
- A list of true or false flags, one for each number.
