## Pattern

Build the numbers that qualify from their primes, instead of testing every candidate.

## Key insight

A number is a multiple of `d` exactly when it holds every prime of `d`, at least as many times as `d` does. So split `d`, start each prime at that count, and multiply up to `n`.

## Questions that lead there

1. Show `question`. Which of these ten numbers doesn't count, and why?
2. How would you test one number for primes other than 2, 3 and 5?
3. What is the simplest way to count them all? Show `every-multiple`, then step through it.
4. How many numbers would that test for `n` of a billion and `d` of 1?
5. What must every multiple of 6 hold? Show `needs`, then step through it.
6. May a multiple of 6 hold a 5? Must it?
7. What if something is left over from `d`? Show `leftover`, then step through it.
8. Now you know the fewest 2s, 3s and 5s. How could you make every number that counts, and nothing else? Show `build`, then step through it.
9. Could two cells of those grids hold the same number?
10. When can each loop stop, and why is that safe?

## Traps

- **Ignoring what is left of d.** Ask: "You counted numbers for d = 7. Does 7 divide any of them?" Let them run `prime-divisor-trap`.
- **Stopping below n.** A number equal to n counts. Let them run `single-hit`, where n and d are both 12.
- **Starting every prime at zero.** That counts numbers that aren't multiples of d. Let them run `typical-four`.
- **Products in 32 bits, in C++ or Java.** Ask what a number just under a billion becomes after one more 5. Let them run `limit-one`.

## Prerequisites

- Splitting a number into its primes.
- Nested loops that multiply instead of adding one.
