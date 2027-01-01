## Pattern

Break every number into primes with a table filled once, and collect the primes in a set.

## Key insight

A prime divides the product exactly when it divides one of the numbers. So never multiply: split each number, and read its smallest prime from a table instead of searching for it.

## Questions that lead there

1. Show `question`. Which primes divide this product, and how many different ones are there?
2. How long would the product of ten thousand numbers be? Could you store it in an ordinary integer?
3. If a prime divides the product, what must it do to at least one of the numbers?
4. Two numbers share a prime. What can you keep the primes in, so it counts once?
5. How would you break up one number with no cleverness at all? Show `test-divisors`, then step through it.
6. In that picture, why does 4 never divide what is left of 20?
7. How many tests does 997 need? What if the list holds 997 ten thousand times?
8. What one fact about each number would make every division work at the first try?
9. How could you work that fact out for all numbers at once? Show `fill-table`, then step through it.
10. When p = 3 reaches 12, why does 12 keep its 2? Why can we stop before p = 5?
11. Now break up 20 with the table. Show `split-by-table`, then step through it.
12. For `nums = [7, 49]`, how far must p go? Show `stop-too-soon`, where it ends one prime too early.

## Traps

- **Stopping the table one prime too early.** Ask which p should mark 49. Let them run `seven-and-forty-nine`.
- **Adding up the primes of each number.** A shared prime is then counted again each time. Let them run `example-1`, which gives 6 instead of 3.
- **Losing the prime left over.** This happens when they test divisors only up to the square root and forget what remains. Let them run `one-prime-value`, which gives 0 instead of 1.
- **Multiplying first.** In a 32-bit integer the product overflows. Let them run `powers-of-two`, where it wraps round to 0 and no prime is found.

## Prerequisites

- What a prime is, and breaking a small number into primes by hand.
- Remainders: `a % b == 0` means b divides a.
- Sets, which keep one copy of each value.
