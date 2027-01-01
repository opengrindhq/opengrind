## Pattern

The Sieve of Eratosthenes over the indices: let each prime strike out its multiples, then keep the characters still standing.

## Key insight

An index that no smaller prime has struck out is prime. A prime `p` can start striking at `p × p`, because any smaller multiple of it has a smaller prime factor and is already gone.

## Questions that lead there

1. Show `question`. Which of these indices are prime? What about 0 and 1?
2. So which characters do you keep, and in what order?
3. How would you test one index, with no cleverness at all? Which is the last divisor you need to try, and why?
4. Show `one-by-one`, then step through it. How often is 2 tried?
5. Once you know that 2 is prime, what do you know about every later even index? Did that take any division?
6. Show `strike-out` and step to 2. What does 3 still being green tell you about 3?
7. Before the next step: which multiple of 3 is the first one still standing? Why is 6 already gone? Now step.
8. Does 4 have anything to strike out? Does 5?
9. At the end, how do you read the answer off the two rows?

## Traps

- **Keeping index 1.** Ask which prime could ever strike out 1. Let them run `two-chars`.
- **Stopping the strikes one index early.** Ask who strikes out index 9 when it is the last one. Let them run `digits`.
- **Stopping the divisor test just before the square root.** Ask which divisor shows that 4 is not prime. Let them run `example-1`.
- **Counting from 1.** Ask what the index of the first character is. Let them run `three-chars`.

## Prerequisites

- What a prime, a divisor and a multiple are.
- An array of flags, one for each index.
- Square roots, to know where a divisor test may stop.
