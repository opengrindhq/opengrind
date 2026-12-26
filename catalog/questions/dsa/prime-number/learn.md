## Pattern

Trial division: test small numbers in turn, and stop once `d × d` is more than `n`.

## Key insight

If `d` divides `n`, so does its partner, `n ÷ d`. The smaller of the two is at most the square root of `n`. If no number from 2 up to there divides `n`, nothing larger does, except `n` itself.

## Questions that lead there

1. Show `question`. Which numbers divide 12, and how many of them would a prime have?
2. How would you check 7 with no cleverness at all? Show `every-number`, then step through it.
3. Which numbers make that slow: the primes, or the others? How many tests would 9973 take?
4. You find that 2 divides 12. What other divisor do you know now, without testing it? Show `partners`, the pairs only.
5. Look at the smaller number of each pair. Could both numbers of a pair be 4 or more? Show the next stage.
6. What comes after the middle? Show the last stage of `partners`.
7. So how far up do you have to test?
8. Show `close-in`, then step through it. Before each step, ask which large numbers the test will rule out.
9. Should the loop include the number whose square is exactly `n`? Show `find-divisor`, then step through it.
10. What should the code do with 0 and 1, and when?

## Traps

- **Calling odd numbers prime.** Ask what divides 9. Let them run `nine`.
- **Stopping one short.** Ask what happens when d times d is exactly the number. Let them run `four`.
- **Rejecting every even number.** Ask which numbers divide 2. Let them run `two`.
- **Calling 0 and 1 prime.** Ask what the loop does when there is nothing to test. Let them run `zero`, then `example-3`.

## Prerequisites

- Loops with an early return, and the remainder operator.
- What a square root is.
