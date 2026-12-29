## Pattern

Work out every primality answer once with a sieve of Eratosthenes, then scan the smaller number of each pair.

## Key insight

Choosing `x` fixes `y` as `n - x`, so there are only about `n / 2` pairs to check. Each check needs two primality answers, and striking out multiples settles all of those answers in one go.

## Questions that lead there

1. Show `question`. Suppose the smaller prime is 3. What must the other one be?
2. So how many pairs are there to check for this `n`? Why can `x` stop at half?
3. How would you test whether one number is prime? Where can that test stop?
4. Show `one-by-one`, then step through it. Which divisor keeps turning up?
5. How many divisions does a prime near a million need?
6. Once you know that 2 is prime, which other numbers can you settle without dividing them?
7. Show `strike-out`, then step through it. Why does 3 start at 9, and not at 6?
8. Why can the striking stop after 4 when `n` is 20?
9. Show `look-up`, then step through it. How much work is each pair now?

## Traps

- **Leaving 1 as a prime.** No prime strikes it out, so its flag must be cleared by hand. A scan that starts at 1 with that flag still set pairs 1 with 7 to make 8. Ask whether both are prime. Let them run `trap-one-is-prime`.
- **Stopping before the middle.** Ask whether the two primes can be equal. Let them run `twin-halves`.
- **Ending the striking one short of the square root.** The root of 28 rounds down to 5. If 5 never takes its turn, 25 stays standing and pairs with 3. Let them run `twenty-eight`.
- **Letting x run past half.** Every pair then comes back a second time, swapped. Let them run `example-1`.

## Prerequisites

- What a prime number is, and why a divisor search can stop at the square root.
- Lists used as flags, one for each number.
