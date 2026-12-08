## Pattern

Reduce a product to the facts that decide its sign, instead of computing it.

## Key insight

The sign of a product is set by two things: whether any factor is zero, and how many factors are negative. The size of each number does not matter, so no multiplication is needed.

## Questions that lead there

1. Which part of each number decides the sign of the product?
2. What is the product when one factor is zero, whatever the other factors are?
3. If no factor is zero, what does each negative factor do to the sign?
4. So what does the count of negatives tell you about the sign?
5. Could the product overflow a 32-bit integer? Does it matter for your answer?
6. Once you meet a zero, do you need to look at the rest?

## Traps

- **Ignoring a zero.** Ask what the product is when one of the numbers is zero. Let them run `zero-in-middle`.
- **Wrapping the product.** Ask what happens to a running product that grows past 32 bits. Let them run `large-twos`.

## Prerequisites

- Loops over arrays.
- The fact that multiplying by a negative number flips the sign.
