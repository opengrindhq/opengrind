## Pattern

Checking for overflow before it happens: compare with a limit instead of working out the result.

## Key insight

The product is copies of one number. Dividing the end of the range by that number, and dropping the fraction, says how many copies fit. The other number is safe when it is no further from zero than that.

## Questions that lead there

1. Show `question`. Is this product inside the range? How do you know?
2. What does the computer hold if it multiplies these in 32 bits?
3. Suppose you have a 64-bit type. What would you do, and in which order?
4. Now suppose 32 bits are all you have. How could you build the product in small steps?
5. Before you add the next copy, what can you check that can't overflow? Show `copies`, then step through it.
6. The loop ended up with one useful number: how many copies fit. What gives you that number at once? Show `divide`, then step through it.
7. What happens when both numbers are negative? Which end of the range matters, and which way does the comparison go? Show `both-negative`, then step through it.
8. What if only one number is negative?
9. Which values of `b` can't you divide by safely?

## Traps

- **Checking only the top.** Ask: "Can a product go below the lowest value?" Let them run `underflow-trap`.
- **Trusting the sign of a 32-bit product.** A product that is big enough wraps back to the right sign. Let them run `wraps-back-trap`.
- **Rounding the limit down.** In Python, `//` rounds a negative limit away from zero and lets one value too many through. Let them run `round-down-trap`.
- **Dividing the lowest value by -1.** In Java the limit wraps, and 1 times -1 is reported as outside. In C++ the program may crash. Let them run `unit-negative`. Python and JavaScript don't have this problem.

## Prerequisites

- Integer division, and what it does with the fraction.
- The range of a 32-bit signed integer, and why it has one more negative value than positive ones.
