## Pattern

The Sieve of Eratosthenes: let each prime strike out its multiples, rather than testing each number on its own.

## Key insight

A number that no smaller prime has struck out is prime. A prime `p` can start striking at `p × p`, because any multiple of it between `p` and there has a smaller prime factor and is already gone.

## Questions that lead there

1. Show `question`. Which of these numbers are prime? Is `n` itself in the row?
2. How would you test one number, with no cleverness at all? Which is the last divisor you need to try, and why?
3. Show `one-by-one`, then step through it. How often is 2 tried?
4. A prime near five million needs over 2,000 divisions. What does that mean for the whole range?
5. Once you know that 2 is prime, what do you know about every later even number? Did that take any division?
6. Show `strike-out` and step to 2. What does 3 still being there tell you about 3?
7. Before the next step: which multiple of 3 is the first one still standing? Why is 6 already gone? Now step.
8. Does 4 have anything to strike out?
9. When can the walk stop? What is left then?

## Traps

- **Counting n itself.** Ask whether a prime equal to n belongs in the count. Let them run `seven-is-prime`.
- **Stopping one short of the root.** Ask which prime has to strike out 121. Let them run `prime-square-below`.
- **No room for the smallest inputs.** Code that sets the flags of 0 and 1 without checking for a tiny input breaks in most languages when there are no such flags. Let them run `zero-bound` or `one-bound`.
- **Testing each number alone.** Ask how many divisions the largest input needs. Let them run `limit-max`.

## Prerequisites

- What a prime, a divisor and a multiple are.
- An array of flags, one for each number.
- Square roots, to know where to stop.
