## Pattern

Combinatorics on prime factors: split the product into primes, count the ways to share out each prime, and multiply.

## Key insight

An array is fixed by which slot each prime factor goes to. Different primes don't affect each other, so their counts multiply. The `e` copies of one prime can share a slot, which gives C(n + e - 1, e) ways (stars and bars).

## Questions that lead there

1. Show `question`. Why are two of the green arrays counted apart when they hold the same numbers?
2. If the last slot holds 4, what must the other two slots multiply to?
3. Which products can some of the slots have at all? Show `slot-by-slot`, then step through it.
4. What does that cost for 10,000 slots, in each of 10,000 queries?
5. What is 12 made of, once you can't split it any further?
6. Forget the 3 for a moment. In how many ways can two 2s go into three slots? Show `copies` up to the ways.
7. How would you write one of those ways as a single line of marks? Now show the lines. How many spots are there, and how many do you choose?
8. Does the place of the 2s change where the 3 can go? Show `every-array`, then step through it.
9. How do you find the primes of a number, and when can you stop trying? Show `split`, then step through it.
10. What does it mean if something above 1 is left at the end?

## Traps

- **Giving every copy its own slot.** C(n, e) misses arrays where one slot takes two copies. Let them run `two-slots-square`.
- **Treating the copies as different.** Each copy picks a slot on its own, which gives n to the power e. Swapping two 2s gives the same array. Let them run `example-1`: it returns 27, not 18.
- **Losing the prime that is left over.** Let them run `example-1`: without the 3 it returns 6.
- **Adding the counts of the primes.** Ask whether one choice for the 2 fits with every choice for the 3. Let them run `example-3`, where adding gives 6 and the answer is 8.
- **Dividing after the modulus.** A reduced number no longer divides evenly. Let them run `top-power-of-two`.

## Prerequisites

- Splitting a number into primes by trial division.
- What "n choose r" counts.
- Working modulo a prime, and dividing with an inverse.
