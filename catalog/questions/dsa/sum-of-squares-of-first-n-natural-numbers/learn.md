## Pattern

A closed-form sum: when a total grows in a regular way, look for one expression that gives it directly.

## Key insight

The sum of the first n squares is a fixed polynomial in n. Once you know it, the answer costs the same for every n, and the loop disappears.

## Questions that lead there

1. What is the total for n = 1, n = 2 and n = 3? Do you see a pattern?
2. How much does the total grow when n goes up by one?
3. If you had a formula, how would you check it on small n?
4. Which numbers in the product are always even, so the division by 6 is exact?
5. How large can the product get for the biggest n, and what type holds it?

## Traps

- **Odd n.** Halving n first drops a factor when n is odd. Ask what n divided by 2 gives for an odd number. Let them run `odd-trap`.
- **Wrapping past 32 bits.** A 32-bit running total goes negative for large n. Ask how big the answer gets. Let them run `overflow-trap`.
- **Missing the last square.** A loop that stops early leaves out n squared. Ask what range the loop covers. Let them run `example-3`.

## Prerequisites

- Basic integer arithmetic and the limits of integer types.
- Spotting a pattern from small cases.
