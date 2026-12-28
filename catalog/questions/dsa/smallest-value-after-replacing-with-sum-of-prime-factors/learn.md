## Pattern

Simulate a process that can only go down, and stop when it stands still. Each step splits a number into its primes by trial division.

## Key insight

The sum of a number's prime factors is never larger than the number. So the values only fall, and the first one that equals its own sum is the smallest.

## Questions that lead there

1. Show `question`. What are the prime factors of 8, and why is the sum 6 and not 2?
2. How would you find the primes of 15 by hand? Which number do you try first?
3. When a divisor works once, what do you try next?
4. Show `split`, then step through it. Why is the 5 of 15 added without ever trying `d = 5`?
5. How do you know that what is left over is prime?
6. What happens at 5, and what would every later round give?
7. Could a sum be larger than its number? Show `boxes`, one stage at a time. What do the plain boxes stand for?
8. When is no box left over?
9. So where in the chain is the smallest value? Show `falling`, then step through it.
10. What one comparison tells you to stop, for a prime and for 4?

## Traps

- **Adding each prime once.** Ask how many times 2 divides 8. Let them run `eight-repeats`: it returns 2, and the answer is 5.
- **Doing only one replacement.** It looks right on 12, which reaches a prime at once. Let them run `example-3`: it returns 14, and the answer is 5.
- **Stopping only at a prime.** Ask what 4 turns into. Let them run `example-2`: the loop never ends.
- **Forgetting the part left over.** Ask what is left of 12 after both 2s are out. Let them run `example-1`: it returns 4, and the answer is 7.
- **Ending the divisor loop one too early.** Testing that d × d is less than what is left, and not "at most", misses a prime squared. Let them run `power-of-three`: 27 falls to 9, and 9 is then taken for a prime. It returns 9, and the answer is 5.

## Prerequisites

- Division with remainder, and what a prime number is.
- A loop inside a loop.
