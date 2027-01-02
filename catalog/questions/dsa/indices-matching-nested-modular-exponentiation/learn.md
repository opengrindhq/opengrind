## Pattern

Modular exponentiation by repeated squaring, run twice for each entry: once with modulus 10, once with modulus m.

## Key insight

A remainder can be taken after every multiplication, because the whole moduli it drops never reach the last remainder. And all the copies in a power are equal, so one squaring works out every pair and halves how many are left.

## Questions that lead there

1. Show `question`. Take the first row. What is its value, and is its index good?
2. Show `entry-by-entry`, then step through it. Which number does the first power hand to the second?
3. How long is 1000 to the power 1000? Do we need all of it?
4. Say a product is 16 and we divide by 10. If you multiply by 2 again, what happens to the whole 10?
5. Show `copy-by-copy`, then step through it. What is dropped at each step, and why is that safe? What changes when the second power starts?
6. How many multiplications does one entry need when both exponents are 1000?
7. The copies are all the same. If you work out one pair, which other pairs do you know?
8. What do you do with a copy that has no partner? Show `pair-the-copies` and take the first two steps.
9. Predict the next row before you step: how many bricks, and what is each worth?
10. At the end of a wall, look down any column. How many green bricks does it have, and what does that prove?
11. Could we shrink the exponent instead, to its remainder by 10? Show `last-digits`, then step through it. How often do the digits repeat?

## Traps

- **Shrinking the exponent by 10.** Ask for the last digit of 2 to the power 10, then of 2 to the power 0. Let them run `reduced-exponent-trap`.
- **Using m for both powers, or 10 for both.** Ask which step each modulus belongs to. Let them run `example-4`.
- **Multiplying the two exponents into one power.** The remainder by 10 sits between the two powers, so they can't be joined. Let them run `example-4`.
- **Losing the copy with no partner.** Halving an odd count rounds down. Ask where the extra one went, then let them run `reduced-exponent-trap`.
- **Squaring the base before using it.** Ask what one copy alone should give. Let them run `example-1`.
- **Working out the full power first.** It overflows a 64-bit integer. Let them run `large-small-moduli`.

## Prerequisites

- What a remainder is, and the mod operator.
- Odd and even numbers, and halving that rounds down.
- How large a 32-bit and a 64-bit integer can get.
