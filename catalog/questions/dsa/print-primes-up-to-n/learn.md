## Pattern

Trial division: test each number with small divisors, and stop once `d × d` is more than the number.

## Key insight

Divisors come in pairs that multiply to `k`, and the smaller of the two is never above the square root of `k`. If nothing up to the root divides `k`, then `k` is prime, and the rest of its row needs no try.

## Questions that lead there

1. Show `question`. Which of these numbers are prime? What about 1, and what about `n`?
2. How would you check one number with no cleverness at all?
3. Show `whole-row`, then step through it. What makes a row turn blue from end to end?
4. Which numbers are cheap to check, and which are expensive? What would a prime near 100,000 cost?
5. You find that 2 divides 100. Which other divisor do you know now, without trying it? Show `partners`, the pairs only.
6. Look at the smaller number of each pair. Could both numbers be above 10? Show the next stage, then the last.
7. So how far do you have to go before you can call a number prime?
8. Show `up-to-root`, then step through it. Before each step, ask which cells will be tried and which will be crossed out.
9. At 9, does 3 get its turn? What would happen if it didn't? Show `one-short`, then step to 4 and to 9.
10. How many tries does the largest input need now?

## Traps

- **Stopping one try early.** Ask what happens when d times d is exactly the number. Let them run `square-trap`.
- **Counting 1 as a prime.** Ask how many divisors 1 has. Let them run `example-3`.
- **Leaving out the last number.** Ask whether n belongs in the list when it is prime. Let them run `three`.
- **Calling every odd number prime.** Ask what divides 9 and 25. Let them run `square-of-prime-25`.
- **Trying every smaller number.** Ask how many tries one large prime takes. Let them run `prime-edge`: in Python it runs past the time limit, and in a faster language it still does over 400 million tries.

## Prerequisites

- A loop inside a loop, and the remainder operator.
- What a prime and a divisor are.
- What a square root is.
